'use client';

import ZoneForm from '@/features/zones/components/zone-form';

export default function ZoneCreateForm() {
  return (
    <ZoneForm 
      initialData={null}
      id="new"
      pageTitle="Tạo khu vực mới"
    />
  );
}
