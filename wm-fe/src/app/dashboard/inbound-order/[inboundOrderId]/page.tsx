import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import InboundViewPage from '@/features/inbound/components/inbound-view-page';
import InboundOrderItemListingPage from '@/features/inbound/components/inbound-item-listing';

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
        <InboundOrderItemListingPage inboundOrderId={params.inboundOrderId} />
      </PageContainer>
    </>
  );
}
