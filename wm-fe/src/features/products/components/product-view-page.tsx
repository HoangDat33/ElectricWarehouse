import { notFound } from 'next/navigation';
import ProductForm from './product-form';
import { getProductById } from '@/services/products';

interface TProductViewPageProps {
  productId: string;
}

export default async function ProductViewPage({ productId }: TProductViewPageProps) {
  let product = null;
  let pageTitle = 'Create New Product';

  if (productId !== 'new') {
    try {
      const response = await getProductById(productId);
      if (!response?.data?.data) {
        notFound();
      }
      product = response.data.data;
      pageTitle = 'Edit Product';
    } catch (error) {
      notFound();
    }
  }

  return <ProductForm initialData={product} pageTitle={pageTitle} />;
}
