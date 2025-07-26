import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import { Label } from '@/components/ui/label';
import InternalTransferViewPage from '@/features/internal-transfer/components/internal-transfer-view-page';
import InternalTransferItemListingPage from '@/features/internal-transfer/components/internal-transfer-item-listing';

export const metadata = {
  title: 'Chi tiết đơn vận chuyển nội bộ'
};

type PageProps = { params: Promise<{ internalTransferId: string }> };

export default async function Page(props: PageProps) {
  const params = await props.params;
  return (
    <>
      <PageContainer scrollable>
        <div className='flex-1 space-y-4'>
          <Suspense fallback={<FormCardSkeleton />}>
            <InternalTransferViewPage Id={params.internalTransferId} />
          </Suspense>
        </div>
        <div className='mt-5'>
          {
            params.internalTransferId == 'new' ? (
              <></>
            ) : (
              <div className='flex flex-col gap-1'>
                <Label className='font-semibold text-2xl'>Thành phần đơn vận chuyển nội bộ</Label>
                <InternalTransferItemListingPage internalTransferId={params.internalTransferId} />
              </div>
            )
          }
        </div>

      </PageContainer>
    </>
  );
}
