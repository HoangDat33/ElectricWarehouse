import { Metadata } from 'next';
import SignInViewPage from '@/features/auth/components/sign-in-view';

export const metadata: Metadata = {
  title: 'Bảo mật | Đăng nhập',
  description: 'Đăng nhập để xác thực.'
};

export default async function Page() {
  return <SignInViewPage />;
}
