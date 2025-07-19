import FormCardSkeleton from '@/components/form-card-skeleton';
import PageContainer from '@/components/layout/page-container';
import { Suspense } from 'react';
import SupplierViewPage from '@/features/supplier/components/supplier-view-page';

export const metadata = {
  title: 'Chi tiết nhà cung cấp'
};

type PageProps = { params: Promise<{ supplierId: string }> };

export default async function Page(props: PageProps) {
  const params = await props.params;
  return (
    <PageContainer scrollable>
      <div className='flex-1 space-y-4'>
        <Suspense fallback={<FormCardSkeleton />}>
          <SupplierViewPage supplierId={params.supplierId} />
        </Suspense>
      </div>
    </PageContainer>
  );
}
