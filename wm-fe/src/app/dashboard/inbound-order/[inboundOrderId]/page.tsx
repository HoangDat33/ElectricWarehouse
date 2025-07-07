import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import InboundViewPage from '@/features/inbound/components/inbound-view-page';
import InboundOrderItemListingPage from '@/features/inbound/components/inbound-item-listing';
import { Label } from '@/components/ui/label';

export const metadata = {
  title: 'Chi tiết đơn nhập hàng'
};

type PageProps = { params: Promise<{ inboundOrderId: string }> };

export default async function Page(props: PageProps) {
  const params = await props.params;
  return (
    <>
      <PageContainer scrollable>
        <div className='flex-1 space-y-4'>
          <Suspense fallback={<FormCardSkeleton />}>
            <InboundViewPage Id={params.inboundOrderId} />
          </Suspense>
        </div>
        <div className='mt-5'>
          {
            params.inboundOrderId == 'new' ? (
              <div className='italic'>Đơn nhập hàng chưa tồn tại Item nào!</div>
            ) : (
              <div className='flex flex-col gap-1'>
                <Label className='font-semibold text-2xl'>Thành phần đơn nhập hàng</Label>
                <InboundOrderItemListingPage inboundOrderId={params.inboundOrderId} />
              </div>
            )
          }
        </div>

      </PageContainer>
    </>
  );
}
