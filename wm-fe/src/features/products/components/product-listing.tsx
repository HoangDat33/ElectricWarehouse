"use client"

import { useMemo, useEffect, useState } from 'react';
import { useQueryState, parseAsInteger, parseAsString } from 'nuqs';

import { getProducts } from '@/services/products';
import { ProductTable } from './product-tables';
import { columns } from './product-tables/columns';
import { Product } from '@/models/models';
// import { getCategories } from '@/services/categories';

export default function ProductListingPage() {
  const [products, setProducts] = useState<Product[]>([]);
  const [totalItem, setTotalItem] = useState(0);
  const [categories, setCategories] = useState<any[]>([]);

  useEffect(() => {
    const fetchProducts = async () => {
      try {
        const response = await getProducts();
        if (response.data.success && Array.isArray(response.data.data)) {
          setProducts(response.data.data);
          setTotalItem(response.data.data.length); 
        }
      } catch (err) {
        console.error('Error fetching products', err);
        setProducts([]);
        setTotalItem(0);
      }
    };
    fetchProducts();
  }, []);

  const categoryOptions = useMemo(
    () =>
      categories.map((category: any) => ({
        label: category.name,
        value: String(category.id)
      })),
    [categories]
  );

  const productColumns = useMemo(
    () => columns(categoryOptions),
    [categoryOptions]
  );

  return (
    <ProductTable
      data={products || []}
      totalItems={totalItem || 0}
      columns={productColumns}
    />
  );
}
