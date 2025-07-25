'use client'

import CustomerForm from './customer-form';
import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { SupplierFormValues } from '@/lib/validations/supplier.schema';
import { getCustomer } from '@/services/customer';

type TCustomerViewPageProps = {
  customerId: string;
};

export default function CustomerViewPage({
    customerId
}: TCustomerViewPageProps) {


  const [data, setData] = useState<SupplierFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (customerId !== 'new') {
        try {
          const data = await getCustomer(customerId);
          console.log(data)
          if (data) {
            setData(data);
          }
        } catch (error) {
          console.error('Error fetching category:', error);
        } finally {
          setLoading(false);
        }
      } else if (customerId !== 'new') {
        router.push('/not-found');
      } else {
        setLoading(false);
      }
    };
    fetchCategory();
  }, [customerId]);

  const pageTitle = customerId === 'new' ? 'Tạo mới khách hàng' : 'Chỉnh sửa khách hàng';

  return <CustomerForm initialData={data} id={customerId} pageTitle={pageTitle} />;
}
