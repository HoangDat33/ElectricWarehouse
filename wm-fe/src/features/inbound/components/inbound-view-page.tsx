'use client'
import InboundOrderForm from './inbound-form';
import { useEffect, useState } from 'react';
import { InboundOrderFormValues } from '@/lib/validations';
import { useRouter } from 'next/navigation';
import { getInboundOrder } from '@/services/inboundOrder';

type TViewPageProps = {
  Id: string;
};

export default function InboundViewPage({
    Id
}: TViewPageProps) {


  const [data, setData] = useState<InboundOrderFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (Id !== 'new') {
        try {
          const data = await getInboundOrder(Id);
          if (data && data.data) {
            setData(data.data);
          }
        } catch (error) {
          console.error('Error fetching category:', error);
        } finally {
          setLoading(false);
        }
      } else if (Id !== 'new') {
        router.push('/not-found');
      } else {
        setLoading(false);
      }
    };
    fetchCategory();
  }, [Id]);

  const pageTitle = Id === 'new' ? 'Tạo mới đơn nhập hàng' : 'Chỉnh sửa đơn nhập hàng';

  return <InboundOrderForm initialData={data} id={Id} pageTitle={pageTitle} />;
}
