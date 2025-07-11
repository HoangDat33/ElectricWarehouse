import Link from 'next/link';
import { Button } from '@/components/ui/button';
import PageContainer from '@/components/layout/page-container';
import { IconArrowLeft } from '@tabler/icons-react';

export default function ZoneNotFound() {
  return (
    <PageContainer>
      <div className="flex flex-col items-center justify-center min-h-[400px] space-y-4">
        <h2 className="text-2xl font-bold">Không tìm thấy khu vực</h2>
        <p className="text-muted-foreground text-center max-w-[500px]">
          Khu vực bạn đang tìm kiếm không tồn tại hoặc đã bị xóa. 
          Vui lòng kiểm tra lại ID khu vực hoặc quay lại danh sách khu vực.
        </p>
        <Button 
          variant="outline"
          asChild
        >
          <Link href="/dashboard/zone">
            <IconArrowLeft className="mr-2 h-4 w-4" />
            Quay lại danh sách
          </Link>
        </Button>
      </div>
    </PageContainer>
  );
}
