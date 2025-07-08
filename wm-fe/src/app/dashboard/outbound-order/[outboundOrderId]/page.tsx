import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import OutboundViewPage from '@/features/outbound/components/outbound-view-page';
import OutboundOrderItemListingPage from '@/features/outbound/components/outbound-item-listing';
import { Label } from '@/components/ui/label';

export const metadata = {
  title: 'Chi tiết đơn nhập hàng'
};

type PageProps = { params: Promise<{ outboundOrderId: string }> };

export default async function Page(props: PageProps) {
  const params = await props.params;
  return (
    <PageContainer scrollable>
      <div className='flex flex-1 flex-col space-y-4'>
        <Suspense fallback={<FormCardSkeleton />}>
          <OutboundViewPage Id={params.outboundOrderId} />
        </Suspense>
      </div>
      <div className='mt-5'>
        {
          params.outboundOrderId == 'new' ? (
            <div className='italic'>Đơn xuất hàng không tồn tại Item nào!</div>
          ) : (
            <div className='flex flex-col gap-1'>
              <Label className='font-semibold text-2xl'>Thành phần đơn xuất hàng</Label>
              <OutboundOrderItemListingPage outboundOrderId={params.outboundOrderId} />
            </div>
          )
        }
      </div>
    </PageContainer>
  );
}
