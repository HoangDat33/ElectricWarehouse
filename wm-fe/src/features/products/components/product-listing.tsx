"use client"

import { useMemo, useEffect, useState } from 'react';
import { getProducts } from '@/services/products';
import { ProductTable } from './product-tables';
import { columns } from './product-tables/columns';
import { Product } from '@/models/models';
import { useQueryState } from 'nuqs';
import { buildODataProductsQuery } from '@/lib/utils';
// import { getCategories } from '@/services/categories';

export default function ProductListingPage() {
  const [products, setProducts] = useState<Product[]>([]);
  const [totalItem, setTotalItem] = useState(0);
  const [categories, setCategories] = useState<any[]>([]);

  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');
  useEffect(() => {
    const fetchProducts = async () => {
      try {
        const queryString = buildODataProductsQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
        });
        const data = await getProducts(queryString);
        if (data) {
          setProducts(data); 
          setTotalItem(data.length); 
        }
      } catch (err) {
        console.error('Error fetching products', err);
        setProducts([]);
        setTotalItem(0);
      }
    };
    fetchProducts();
  }, [search, page, limit, status]);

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
