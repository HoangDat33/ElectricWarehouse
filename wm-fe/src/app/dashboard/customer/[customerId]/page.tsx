import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import CustomerViewPage from '@/features/customer/components/customer-view-page';
import { Label } from '@/components/ui/label';
import OutboundOrderListingForCustomerPage from '@/features/outbound/components/outbound-listing-for-customer';

export const metadata = {
  title: 'Chi tiết khách hàng'
};

type PageProps = { params: Promise<{ customerId: string }> };

export default async function Page(props: PageProps) {
  const params = await props.params;
  return (
    <>
      <PageContainer scrollable>
      <div className='flex-1 space-y-4'>
        <Suspense fallback={<FormCardSkeleton />}>
          <CustomerViewPage customerId={params.customerId} />
        </Suspense>
      </div>
      <div className='mt-5'>
          {
            params.customerId == 'new' ? (
              <></>
            ) : (
              <div className='flex flex-col gap-1'>
                <Label className='font-semibold text-2xl'>Đơn xuất hàng của khách hàng</Label>
                <OutboundOrderListingForCustomerPage customerId={params.customerId} />
              </div>
            )
          }
        </div>
    </PageContainer>
    </>
  );
}
