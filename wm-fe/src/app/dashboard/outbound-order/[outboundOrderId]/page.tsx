import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import OutboundViewPage from '@/features/outbound/components/outbound-view-page';
import OutboundOrderItemListingPage from '@/features/outbound/components/outbound-item-listing';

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
      <Suspense>
        <OutboundOrderItemListingPage outboundOrderId={params.outboundOrderId} />
      </Suspense>
    </PageContainer>
  );
}
