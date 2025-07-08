import PageContainer from '@/components/layout/page-container';
import ProfileViewPage from '@/features/profile/components/profile-view-page';

export const metadata = {
  title: 'Dashboard : Thông tin cá nhân',
};

export default async function Page() {
  return (
    <>
      <PageContainer scrollable>
        <div className='flex-1 space-y-4'>
          <ProfileViewPage />
        </div>
      </PageContainer>
    </>
  );
}
