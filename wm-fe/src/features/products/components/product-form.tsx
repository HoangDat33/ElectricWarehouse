'use client';

import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage
} from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue
} from '@/components/ui/select';
import { Textarea } from '@/components/ui/textarea';
import { Product } from '@/models/models';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import * as z from 'zod';
import { useEffect, useState } from 'react';
import { getCategory } from '@/services/category';
import { createProduct, updateProduct } from '@/services/products';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';
import { getZones, getAvailableZones, updateZoneOccupiedCapacity, getZoneById } from '@/services/zone';
import { createProductLocation } from '@/services/product-location';
import { buildODataQuery } from '@/lib/utils';
import { Switch } from '@/components/ui/switch';
import * as XLSX from 'xlsx';
import { get } from 'http';

export default function ProductForm({
  initialData,
  pageTitle
}: {
  initialData: Product | null;
  pageTitle: string;
}) {
  const [categories, setCategories] = useState<any[]>([]);
  const [zones, setZones] = useState<any[]>([]); // Thêm state cho zones
  const [showFileInput, setShowFileInput] = useState(false);
  const [file, setFile] = useState<File | null>(null);
  const router = useRouter();

  useEffect(() => {
    async function fetchCategories() {
      try {
        const response = await getCategory();
        setCategories(response.data?.data || []);
      } catch (error) {
        toast.error('Không thể tải danh sách danh mục');
        setCategories([]);
      }
    }
    async function fetchZones() {
      try {
        const response = await getAvailableZones(''); // Lấy tất cả zones
        setZones(response);
      } catch (error) {
        toast.error('Không thể tải danh sách zone');
        setZones([]);
      }
    }
    fetchCategories();
    fetchZones();
  }, []);

  // Tạo schema động dựa vào initialData
  const formSchema = z.object({
    serialNumber: z.string().min(1, { message: 'Serial number is required.' }),
    status: z.enum(['0', '1', '2']),
    sku: z.string().optional(),
    name: z.string().min(2, {
      message: 'Product name must be at least 2 characters.'
    }),
    description: z.string().min(10, {
      message: 'Description must be at least 10 characters.'
    }),
    price: z.number(),
    categoryId: z.string(),
    unit: z.string().min(1, { message: 'Unit is required.' }),
    barcode: z.string().min(1, { message: 'Barcode is required.' }),
    batchTracking: z.boolean(),
    warrantyPeriod: z.string().optional(),
    zoneId: initialData
      ? z.string().optional() // update: không required
      : z.string().min(1, { message: 'Zone is required.' }), // create: required
  });

  const defaultValues: z.infer<typeof formSchema> = {
    serialNumber: initialData?.serialNumber || '',
    status: initialData && typeof initialData.status !== 'undefined' ? (initialData.status.toString() as '0' | '1' | '2') : '1',
    sku: initialData?.sku || '',
    name: initialData?.name || '',
    description: initialData?.description || '',
    price: initialData?.price || 0,
    categoryId: initialData?.categoryId || '',
    unit: initialData?.unit || '',
    barcode: initialData?.barcode || '',
    batchTracking: initialData?.batchTracking || false,
    warrantyPeriod: initialData?.WarrantyPeriod || '',
    zoneId: '', // default zoneId
  };

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues
  });

  async function onSubmit(values: z.infer<typeof formSchema>) {
    try {
      const payload = {
        Id: initialData?.id,
        SerialNumber: values.serialNumber,
        Status: Number(values.status),
        SKU: values.sku,
        Name: values.name,
        Description: values.description,
        Price: Number(values.price),
        CategoryId: values.categoryId,
        Unit: values.unit,
        Barcode: values.barcode,
        BatchTracking: values.batchTracking,
        WarrantyPeriod: values.warrantyPeriod ? new Date(values.warrantyPeriod).toISOString() : null,
      };
      if (initialData && initialData.id) {
        await updateProduct(payload);
        toast.success('Cập nhật sản phẩm thành công');
      } else {
        // Tạo mới product
        const res = await createProduct(payload);
        const productId = res?.data?.data?.id;
        console.log('productId:', productId, 'zoneId:', values.zoneId);
        if (productId && values.zoneId) {
          // Tạo product location
          await createProductLocation({
            productId,
            zoneId: values.zoneId
          });
          
          // Lấy thông tin zone hiện tại và cập nhật occupied capacity
          try {
            const currentZone = await getZoneById(values.zoneId);
            if (currentZone) {
              const newOccupiedCapacity = Number(currentZone.occupiedCapacity) + 1;
              console.log('newOccupiedCapacity:', newOccupiedCapacity);
              await updateZoneOccupiedCapacity(
                values.zoneId,
                {
                  occupiedCapacity: newOccupiedCapacity
                }
              );

              toast.success('Thêm sản phẩm thành công và đã cập nhật occupied capacity');
            } else {
              toast.success('Thêm sản phẩm thành công');
            }
          } catch (error) {
            console.error('Lỗi khi cập nhật occupied capacity:', error);
            toast.success('Thêm sản phẩm thành công');
          }
        } else {
          toast.success('Thêm sản phẩm thành công');
        }
      }
      router.push('/dashboard/product');
    } catch (error: any) {
      toast.error(error?.message || 'Có lỗi xảy ra');
    }
  }

  // Thêm hàm xử lý upload file CSV
  const handleFileUpload = async () => {
    if (!file) return;
    // Lấy zoneId từ form
    const zoneId = form.getValues('zoneId');
    if (!zoneId) {
      toast.error('Vui lòng chọn zone trước khi upload file!');
      return;
    }
    const reader = new FileReader();
    reader.onload = async (e) => {
      const data = new Uint8Array(e.target?.result as ArrayBuffer);
      const workbook = XLSX.read(data, { type: 'array' });
      const sheetName = workbook.SheetNames[0];
      const worksheet = workbook.Sheets[sheetName];
      const jsonData = XLSX.utils.sheet_to_json(worksheet, { header: 1 }) as any[][];
      const products = jsonData.slice(1).filter(row => (row as any[]).length >= 9);

      // Lấy thông tin zone
      const currentZone = await getZoneById(zoneId);
      const remaining = currentZone ? Number(currentZone.capacity) - Number(currentZone.occupiedCapacity) : 0;

      if (products.length > remaining) {
        toast.error(`Zone này chỉ còn chứa được ${remaining} sản phẩm!`);
        return;
      }

      // Thêm từng sản phẩm vào zone đã chọn
      let successCount = 0;
      for (const row of products) {
        const [serialNumber, sku, name, description, price, categoryId, unit, barcode, batchTracking, warrantyPeriod] = row as any[];
        const payload = {
          serialNumber: String(serialNumber ?? ''),
          status: 1,
          sku: sku ? String(sku) : `SKU-${serialNumber ?? Date.now()}`,
          name: String(name ?? ''),
          description: String(description ?? ''),
          price: Number(price),
          categoryId: String(categoryId ?? ''),
          unit: String(unit ?? ''),
          barcode: String(barcode ?? ''),
          batchTracking: batchTracking === 'true' || batchTracking === true,
          warrantyPeriod: warrantyPeriod ? new Date(warrantyPeriod).toISOString() : null,
        };
        try {
          const res = await createProduct(payload);
          const productId = res?.data?.data?.id;
          if (productId) {
            await createProductLocation({ productId, zoneId });
            successCount++;
          }
        } catch (err) {
          console.error('Lỗi khi thêm product từ file:', err);
        }
      }
      // Chỉ cộng occupiedCapacity với số product thêm thành công
      if (successCount > 0 && currentZone) {
        await updateZoneOccupiedCapacity(zoneId, {
          occupiedCapacity: Number(currentZone.occupiedCapacity) + successCount,
        });
      }
      toast.success('Đã thêm danh sách sản phẩm từ file Excel!');
      router.push('/dashboard/product');
    };
    reader.readAsArrayBuffer(file);
  };

  return (
    <Card className='mx-auto w-full'>
      <CardHeader>
        <CardTitle className='text-left text-2xl font-bold'>
          {pageTitle}
        </CardTitle>
        {/* Ẩn phần upload file khi update */}
        { !initialData && (
          <div>
            <div className="mb-4 flex items-center gap-2">
              <Switch checked={showFileInput} onCheckedChange={setShowFileInput} id="toggle-file-input" />
              <label htmlFor="toggle-file-input" className="cursor-pointer select-none">
                Thêm danh sách product từ file
              </label>
            </div>
          </div>
        )}
      </CardHeader>
      <CardContent>
        <Form {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className='space-y-8'>
            {/* Trường chọn zone luôn hiển thị */}
            <FormField
              control={form.control}
              name='zoneId'
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Zone</FormLabel>
                  <Select
                    onValueChange={field.onChange}
                    value={field.value}
                    disabled={!!initialData} // disable khi update
                  >
                    <FormControl>
                      <SelectTrigger>
                        <SelectValue placeholder='Chọn zone' />
                      </SelectTrigger>
                    </FormControl>
                    <SelectContent>
                      {zones.map((zone) => (
                        <SelectItem key={zone.id} value={zone.id}>{zone.name}</SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                  <FormMessage />
                </FormItem>
              )}
            />
            {/* Nếu KHÔNG upload file thì hiển thị các trường nhập liệu và nút submit */}
            {!showFileInput && (
              <>
                <div className='grid grid-cols-1 gap-6 md:grid-cols-2'>
                  <FormField
                    control={form.control}
                    name='serialNumber'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Serial Number</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập số serial' {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='status'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Trạng thái</FormLabel>
                        <FormControl>
                          <Select
                            onValueChange={field.onChange}
                            value={field.value}
                          >
                            <SelectTrigger>
                              <SelectValue placeholder='Chọn trạng thái' />
                            </SelectTrigger>
                            <SelectContent>
                              <SelectItem value='1'>Hoạt động</SelectItem>
                              <SelectItem value='0'>Không hoạt động</SelectItem>
                              <SelectItem value='2'>Tạm dừng</SelectItem>
                            </SelectContent>
                          </Select>
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='sku'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>SKU</FormLabel>
                        <FormControl>
                          <Input
                            placeholder='Nhập mã SKU'
                            {...field}
                          />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='name'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Product Name</FormLabel>
                        <FormControl>
                          <Input placeholder='Enter product name' {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='categoryId'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Category</FormLabel>
                        <Select
                          onValueChange={field.onChange}
                          value={field.value}
                        >
                          <FormControl>
                            <SelectTrigger>
                              <SelectValue placeholder='Select category' />
                            </SelectTrigger>
                          </FormControl>
                          <SelectContent>
                            {categories.map((cat) => (
                              <SelectItem key={cat.id} value={cat.id}>{cat.name}</SelectItem>
                            ))}
                          </SelectContent>
                        </Select>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='price'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Price</FormLabel>
                        <FormControl>
                          <Input
                            type='number'
                            step='0.01'
                            placeholder='Enter price'
                            {...field}
                            onChange={e => field.onChange(e.target.value === '' ? '' : Number(e.target.value))}
                          />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                </div>
                <FormField
                  control={form.control}
                  name='description'
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Description</FormLabel>
                      <FormControl>
                        <Textarea
                          placeholder='Enter product description'
                          className='resize-none'
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <FormField
                  control={form.control}
                  name='unit'
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Unit</FormLabel>
                      <FormControl>
                        <Input placeholder='Enter unit' {...field} />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <FormField
                  control={form.control}
                  name='barcode'
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Barcode</FormLabel>
                      <FormControl>
                        <Input placeholder='Enter barcode' {...field} />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <FormField
                  control={form.control}
                  name='batchTracking'
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Batch Tracking</FormLabel>
                      <FormControl>
                        <Select
                          onValueChange={val => field.onChange(val === 'true')}
                          value={field.value ? 'true' : 'false'}
                        >
                          <SelectTrigger>
                            <SelectValue placeholder='Select batch tracking' />
                          </SelectTrigger>
                          <SelectContent>
                            <SelectItem value='true'>Có</SelectItem>
                            <SelectItem value='false'>Không</SelectItem>
                          </SelectContent>
                        </Select>
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <FormField
                  control={form.control}
                  name='warrantyPeriod'
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Ngày bảo hành</FormLabel>
                      <FormControl>
                        <Input type='date' {...field} />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <Button type='submit'>
                  {initialData && initialData.sku ? 'Cập nhật' : 'Thêm sản phẩm'}
                </Button>
              </>
            )}
            {/* Nếu upload file thì chỉ hiện phần upload file */}
            {showFileInput && (
              <div className="mb-4 flex gap-2 items-center">
                <input
                  type="file"
                  accept=".csv, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, application/vnd.ms-excel"
                  onChange={e => setFile(e.target.files?.[0] || null)}
                />
                {file && (
                  <Button type="button" onClick={handleFileUpload}>
                    Thêm danh sách sản phẩm từ file
                  </Button>
                )}
              </div>
            )}
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
