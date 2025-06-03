import { Label } from '@/components/ui/label';
import { Metadata } from 'next';
import Link from 'next/link';
import UserAuthForm from './user-auth-form';

export const metadata: Metadata = {
  title: 'Đăng nhập',
  description: 'Bảo mật hệ thống.'
};

export default function SignInViewPage() {
  return (
    <div className='flex h-screen items-center justify-center bg-background'>
      <div className='flex flex-col items-center min-w-50 space-y-2 px-4 sm:px-6 md:px-8'>
        <Label className='text-2xl font-semibold'>Đăng nhập</Label>
        <Label className='text-sm text-muted-foreground'>
          Đăng nhập để truy cập vào hệ thống.
        </Label>
        <UserAuthForm />
        <p className='text-muted-foreground px-8 text-center text-sm'>
          Bằng cách nhấp vào tiếp tục, bạn đồng ý với chúng tôi{' '}
          <Link
            href='/terms'
            className='hover:text-primary underline underline-offset-4'
          >
            Điều khoản dịch vụ
          </Link>{' '}
          và{' '}
          <Link
            href='/privacy'
            className='hover:text-primary underline underline-offset-4'
          >
            Chính sách bảo mật
          </Link>
          .
        </p>
      </div>
    </div>
  );
}
