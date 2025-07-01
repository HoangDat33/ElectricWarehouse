'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import ProductForm from './product-form';
import { getProductById } from '@/services/products';
import { Product } from '@/models/models';

interface TProductViewPageProps {
  productId: string;
}

export default function ProductViewPage({ productId }: TProductViewPageProps) {
  const [product, setProduct] = useState<Product | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchProduct = async () => {
      if (productId !== 'new') {
        try {
          const response = await getProductById(productId);
          if (response && response.data && response.data.data) {
            setProduct(response.data.data);
          }
        } catch (error) {
          console.error('Error fetching product:', error);
        } finally {
          setLoading(false);
        }
      } else {
        setLoading(false);
      }
    };
    fetchProduct();
  }, [productId, router]);

  const pageTitle = productId === 'new' ? 'Tạo mới sản phẩm' : 'Chỉnh sửa sản phẩm';

  if (loading) return <div>Đang tải...</div>;

  return <ProductForm initialData={product} pageTitle={pageTitle} />;
}
