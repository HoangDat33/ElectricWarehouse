'use client'
import { useEffect, useState } from 'react';
import { InternalTransferFormValues } from '@/lib/validations';
import { useRouter } from 'next/navigation';
import InternalTransferForm from './internal-transfer-form';
import { getInternalTransfer } from '@/services/internal-transfer';

type TViewPageProps = {
  Id: string;
};

export default function InternalTransferViewPage({
    Id
}: TViewPageProps) {


  const [data, setData] = useState<InternalTransferFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (Id !== 'new') {
        try {
          const data = await getInternalTransfer(Id);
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

  const pageTitle = Id === 'new' ? 'Tạo mới đơn vận chuyển nội bộ' : 'Chỉnh sửa đơn vận chuyển nội bộ';

  return <InternalTransferForm initialData={data} id={Id} pageTitle={pageTitle} />;
}
