import PageContainer from '@/components/layout/page-container';
import { notFound } from 'next/navigation';
import ZoneForm from '@/features/zones/components/zone-form';
import { getZoneById } from '@/services/zone';

export const metadata = {
  title: 'Chỉnh sửa vùng chứa hàng'
};

interface ZoneEditPageProps {
  params: {
    zoneId: string;
  };
}

export default async function ZoneEditPage({ params }: ZoneEditPageProps) {
  const zoneId = params.zoneId;
  
  try {
    // Fetch zone data
    const zoneData = await getZoneById(zoneId);
    
    if (!zoneData) {
      notFound();
    }

    return (
      <PageContainer scrollable={true}>
        <ZoneForm 
          id={zoneId} 
          initialData={zoneData} 
          pageTitle="Chỉnh sửa khu vực"
        />
      </PageContainer>
    );
  } catch (error) {
    notFound();
  }
}
