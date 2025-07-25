import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import SupplierViewPage from '@/features/supplier/components/supplier-view-page';
import InboundOrderListingForSupplierPage from '@/features/inbound/components/inbound-listing-for-supplier';
import { Label } from '@/components/ui/label';

export const metadata = {
  title: 'Chi tiết nhà cung cấp'
};

type PageProps = { params: Promise<{ supplierId: string }> };

export default async function Page(props: PageProps) {
  const params = await props.params;
  return (
    <>
      <PageContainer scrollable>
        <div className='flex-1 space-y-4'>
          <Suspense fallback={<FormCardSkeleton />}>
            <SupplierViewPage supplierId={params.supplierId} />
          </Suspense>
        </div>
        <div className='mt-5'>
          {
            params.supplierId == 'new' ? (
              <></>
            ) : (
              <div className='flex flex-col gap-1'>
                <Label className='font-semibold text-2xl'>Đơn nhập hàng của nhà cung cấp</Label>
                <InboundOrderListingForSupplierPage supplierId={params.supplierId} />
              </div>
            )
          }
        </div>
      </PageContainer>
    </>
  );
}
