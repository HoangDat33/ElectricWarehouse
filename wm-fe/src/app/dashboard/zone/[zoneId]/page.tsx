import React from 'react';
import { getZoneById } from '@/services/zone';
import ZoneDetail from '@/features/zones/components/zone-detail';

export default async function ZoneDetailPage({ params }: { params: { zoneId: string } }) {
  const zoneData = await getZoneById(params.zoneId);

  if (!zoneData) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-center">
          <h2 className="text-lg font-semibold">Không tìm thấy khu vực</h2>
          <p className="text-muted-foreground">Khu vực với ID này không tồn tại hoặc đã bị xóa.</p>
        </div>
      </div>
    );
  }

  return <ZoneDetail data={zoneData} />;
}
