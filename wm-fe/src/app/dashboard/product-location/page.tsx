'use client';

import { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Plus } from 'lucide-react';
import { getProductLocations } from '@/services/product-location';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';

export default function ProductLocationPage() {
  const [productLocations, setProductLocations] = useState([]);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    fetchProductLocations();
  }, []);

  const fetchProductLocations = async () => {
    try {
      setLoading(true);
      const response = await getProductLocations();
      setProductLocations(response.data || []);
    } catch (error: any) {
      toast.error(error?.message || 'Lỗi khi tải danh sách product location');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex-1 space-y-4 p-4 md:p-8 pt-6">
      <div className="flex items-center justify-between space-y-2">
        <h2 className="text-3xl font-bold tracking-tight">Product Locations</h2>
        <div className="flex items-center space-x-2">
          <Button onClick={() => router.push('/dashboard/product-location/create')}>
            <Plus className="mr-2 h-4 w-4" />
            Add Product Location
          </Button>
        </div>
      </div>
      <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">
              Total Product Locations
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{productLocations.length}</div>
          </CardContent>
        </Card>
      </div>
      <Card>
        <CardHeader>
          <CardTitle>Product Locations</CardTitle>
        </CardHeader>
        <CardContent>
          {loading ? (
            <div className="flex items-center justify-center h-32">
              <div className="text-center">Loading...</div>
            </div>
          ) : (
            <div className="space-y-4">
              {productLocations.length === 0 ? (
                <div className="text-center text-muted-foreground">
                  No product locations found
                </div>
              ) : (
                <div className="grid gap-4">
                  {productLocations.map((location: any) => (
                    <div key={location.id} className="border rounded-lg p-4">
                      <div className="flex justify-between items-start">
                        <div>
                          <h3 className="font-semibold">{location.product?.name}</h3>
                          <p className="text-sm text-muted-foreground">
                            SKU: {location.product?.sku}
                          </p>
                          <p className="text-sm text-muted-foreground">
                            Zone: {location.zone?.name}
                          </p>
                        </div>
                        <div className="text-sm text-muted-foreground">
                          Updated: {new Date(location.updateAt).toLocaleDateString()}
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
} 