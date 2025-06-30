'use client'
import { fakeProducts, Product } from '@/constants/mock-api';
import { notFound } from 'next/navigation';
import UserForm from './user-form';
import { getUser } from '@/services/user';
import { useEffect, useState } from 'react';
import { UserFormValues } from '@/lib/validations';
import { useRouter } from 'next/navigation';
import { isGuid } from '@/lib/utils';

type TUserViewPageProps = {
  userId: string;
};

export default function UserViewPage({
    userId
}: TUserViewPageProps) {


  const [data, setData] = useState<UserFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (userId !== 'new') {
        try {
          const data = await getUser(userId);
          if (data && data.data) {
            //const mappedData = mapCategoryToFormValues(data.data);
            console.log(data.data)
            setData(data.data);
          }
        } catch (error) {
          console.error('Error fetching category:', error);
        } finally {
          setLoading(false);
        }
      } else if (userId !== 'new') {
        router.push('/not-found');
      } else {
        setLoading(false);
      }
    };
    fetchCategory();
  }, [userId]);

  const pageTitle = userId === 'new' ? 'Tạo mới người dùng' : 'Chỉnh sửa người dùng';

  return <UserForm initialData={data} id={userId} pageTitle={pageTitle} />;
}
