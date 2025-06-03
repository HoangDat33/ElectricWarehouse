import { redirect } from 'next/navigation';

export const metadata = {
  title: 'Quản lí kho hàng',
  description: 'Quản lí kho hàng một cách hiệu quả và dễ dàng.',
};

export default async function Dashboard() {
  return redirect('/dashboard/overview');
}
