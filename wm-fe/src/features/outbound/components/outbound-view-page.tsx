'use client'
import OutboundOrderForm from './outbound-form';
import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { OutboundOrderFormValues } from '@/lib/validations';
import { getOutboundOrder } from '@/services/outboudOrder';

type TViewPageProps = {
  Id: string;
};

export default function OutboundViewPage({
    Id
}: TViewPageProps) {


  const [data, setData] = useState<OutboundOrderFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (Id !== 'new') {
        try {
          const data = await getOutboundOrder(Id);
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

  const pageTitle = Id === 'new' ? 'Tạo mới đơn xuất hàng' : 'Chỉnh sửa đơn xuất hàng';

  return <OutboundOrderForm initialData={data} id={Id} pageTitle={pageTitle} />;
}
