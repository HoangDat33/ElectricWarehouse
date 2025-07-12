import PageContainer from '@/components/layout/page-container';
import ZoneListingPage from '@/features/zones/components/zone-listing';
import { Suspense } from 'react';

export const metadata = {
  title: 'Vùng chứa hàng'
};

export default function Page() {
  return (
    <PageContainer scrollable={true}>
      <Suspense fallback={<div>Loading...</div>}>
        <ZoneListingPage />
      </Suspense>
    </PageContainer>
  );
}
