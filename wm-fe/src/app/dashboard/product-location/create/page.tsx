'use client';

import { useState, useEffect } from 'react';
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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue
} from '@/components/ui/select';
import { createProductLocation } from '@/services/product-location';
import { getProducts } from '@/services/products';
import { getZones, updateZoneOccupiedCapacity } from '@/services/zone';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import * as z from 'zod';

const formSchema = z.object({
  productId: z.string().min(1, { message: 'Product is required.' }),
  zoneId: z.string().min(1, { message: 'Zone is required.' }),
});

export default function CreateProductLocationPage() {
  const [products, setProducts] = useState<any[]>([]);
  const [zones, setZones] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const router = useRouter();

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      productId: '',
      zoneId: '',
    },
  });

  useEffect(() => {
    fetchProducts();
    fetchZones();
  }, []);

  const fetchProducts = async () => {
    try {
      const response = await getProducts();
      if (response.data.success && Array.isArray(response.data.data)) {
        setProducts(response.data.data);
      }
    } catch (error: any) {
      toast.error('Lỗi khi tải danh sách sản phẩm');
    }
  };

  const fetchZones = async () => {
    try {
      const response = await getZones('');
      setZones(response.data || []);
    } catch (error: any) {
      toast.error('Lỗi khi tải danh sách zone');
    }
  };

  const onSubmit = async (values: z.infer<typeof formSchema>) => {
    try {
      setLoading(true);
      
      // Tạo product location
      await createProductLocation({
        productId: values.productId,
        zoneId: values.zoneId
      });
      
      // Lấy thông tin zone hiện tại và cập nhật occupied capacity
      console.log('Bắt đầu cập nhật occupied capacity cho zone:', values.zoneId);
      const currentZone = zones.find((zone: any) => zone.id === values.zoneId);
      
      console.log('Zone hiện tại:', currentZone);
      
      if (currentZone) {
        const newOccupiedCapacity = currentZone.occupiedCapacity + 1;
        console.log('Occupied capacity hiện tại:', currentZone.occupiedCapacity);
        console.log('Occupied capacity mới:', newOccupiedCapacity);
        
        console.log('Gọi API updateZoneOccupiedCapacity...');
        await updateZoneOccupiedCapacity(values.zoneId, newOccupiedCapacity);
        console.log('API updateZoneOccupiedCapacity thành công');
        
        toast.success('Tạo product location thành công và đã cập nhật occupied capacity');
      } else {
        console.log('Không tìm thấy zone với ID:', values.zoneId);
        toast.success('Tạo product location thành công');
      }
      
      router.push('/dashboard/product-location');
    } catch (error: any) {
      toast.error(error?.message || 'Có lỗi xảy ra');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex-1 space-y-4 p-4 md:p-8 pt-6">
      <Card className="mx-auto w-full max-w-2xl">
        <CardHeader>
          <CardTitle className="text-left text-2xl font-bold">
            Tạo Product Location
          </CardTitle>
        </CardHeader>
        <CardContent>
          <Form {...form}>
            <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
              <FormField
                control={form.control}
                name="productId"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Sản phẩm</FormLabel>
                    <Select onValueChange={field.onChange} value={field.value}>
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Chọn sản phẩm" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        {products.map((product: any) => (
                          <SelectItem key={product.id} value={product.id}>
                            {product.name} ({product.sku})
                          </SelectItem>
                        ))}
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="zoneId"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Zone</FormLabel>
                    <Select onValueChange={field.onChange} value={field.value}>
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Chọn zone" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        {zones.map((zone: any) => (
                          <SelectItem key={zone.id} value={zone.id}>
                            {zone.name} (Occupied: {zone.occupiedCapacity}/{zone.capacity})
                          </SelectItem>
                        ))}
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <div className="flex justify-end space-x-2">
                <Button
                  type="button"
                  variant="outline"
                  onClick={() => router.push('/dashboard/product-location')}
                >
                  Hủy
                </Button>
                <Button type="submit" disabled={loading}>
                  {loading ? 'Đang tạo...' : 'Tạo Product Location'}
                </Button>
              </div>
            </form>
          </Form>
        </CardContent>
      </Card>
    </div>
  );
} 