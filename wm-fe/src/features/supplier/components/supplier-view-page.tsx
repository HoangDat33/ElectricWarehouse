'use client'

import SupplierForm from './supplier-form';
import { getUser } from '@/services/user';
import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { SupplierFormValues } from '@/lib/validations/supplier.schema';

type TUserViewPageProps = {
  supplierId: string;
};

export default function SupplierViewPage({
    supplierId
}: TUserViewPageProps) {


  const [data, setData] = useState<SupplierFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (supplierId !== 'new') {
        try {
          const data = await getUser(supplierId);
          if (data && data.data) {
            setData(data.data);
          }
        } catch (error) {
          console.error('Error fetching category:', error);
        } finally {
          setLoading(false);
        }
      } else if (supplierId !== 'new') {
        router.push('/not-found');
      } else {
        setLoading(false);
      }
    };
    fetchCategory();
  }, [supplierId]);

  const pageTitle = supplierId === 'new' ? 'Tạo mới nhà cung cấp' : 'Chỉnh sửa nhà cung cấp';

  return <SupplierForm initialData={data} id={supplierId} pageTitle={pageTitle} />;
}
