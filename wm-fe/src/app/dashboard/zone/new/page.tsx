import { Metadata } from "next";
import ZoneCreateForm from "./zone-create-form";
import PageContainer from "@/components/layout/page-container";
import { Heading } from "@/components/ui/heading";
import { Separator } from "@/components/ui/separator";

export const metadata: Metadata = {
  title: 'Thêm mới vùng chứa hàng',
  description: 'Tạo vùng chứa hàng mới trong hệ thống'
};

export default async function ZoneNewPage() {
  return (
    <PageContainer scrollable={true}>
      <div className='flex flex-1 flex-col space-y-4'>
        <Heading
          title='Thêm mới vùng chứa hàng'
          description='Tạo vùng chứa hàng mới'
        />
        <Separator />
        <ZoneCreateForm />
      </div>
    </PageContainer>
  );
}
