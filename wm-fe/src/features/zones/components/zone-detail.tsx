'use client';

import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Zone } from '@/models/models';
import { formatNumber } from '@/lib/format';
import { formatDateTime, getRelativeTime } from '@/lib/date';
import { formatZoneStatus, getZoneStatusColor } from '../lib/zone-utils';
import { Badge } from '@/components/ui/badge';
import { useRouter } from 'next/navigation';
import { IconArrowLeft, IconEdit, IconTrash } from '@tabler/icons-react';
import { useState } from 'react';
import { AlertModal } from '@/components/modal/alert-modal';
import { deleteZone, updateZoneStatus } from '@/services/zone';
import { toast } from 'sonner';
import { Progress } from '@/components/ui/progress';
import { ZoneStatus } from '@/constants/status';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

interface ZoneDetailProps {
  data: Zone;
}

export default function ZoneDetail({ data }: ZoneDetailProps) {
  const router = useRouter();
  const [open, setOpen] = useState(false);
  const [loading, setLoading] = useState(false);
  const [currentStatus, setCurrentStatus] = useState<number>(data.status);
  
  const capacity = parseFloat(data.capacity.toString());
  const occupied = parseFloat(data.occupiedCapacity.toString());
  const percentage = capacity > 0 ? (occupied / capacity) * 100 : 0;

  const handleStatusChange = async (value: string) => {
    try {
      setLoading(true);
      const newZoneStatus = parseInt(value, 10);
      await updateZoneStatus(data.id, newZoneStatus);
      setCurrentStatus(newZoneStatus);
      toast.success('Cập nhật trạng thái thành công');
      router.refresh();
    } catch (error: any) {
      toast.error('Xảy ra lỗi khi cập nhật trạng thái');
      console.error(error);
      // Revert status on error
      setCurrentStatus(data.status);
    } finally {
      setLoading(false);
    }
  };

  const onDelete = async () => {
    try {
      setLoading(true);
      await deleteZone(data.id);
      toast.success('Xóa vùng chứa hàng thành công');
      router.push('/dashboard/zone');
      router.refresh();
    } catch (error: any) {
      toast.error('Xảy ra lỗi khi xóa vùng chứa hàng');
      console.error(error);
    } finally {
      setOpen(false);
      setLoading(false);
    }
  };

  const formattedCreatedAt = formatDateTime(data.createdAt);
  const formattedUpdatedAt = formatDateTime(data.updatedAt);
  const relativeUpdatedAt = getRelativeTime(data.updatedAt);

  return (
    <>
      <AlertModal
        isOpen={open}
        onClose={() => setOpen(false)}
        onConfirm={onDelete}
        loading={loading}
      />
      <div className="flex flex-col gap-6">
        <div className="flex items-center gap-2">
          <Button 
            variant="outline"
            size="sm"
            onClick={() => router.back()}
          >
            <IconArrowLeft className="mr-2 h-4 w-4" />
            Quay lại
          </Button>
          <Button
            variant="outline"
            size="sm"
            onClick={() => router.push(`/dashboard/zone/${data.id}/edit`)}
          >
            <IconEdit className="mr-2 h-4 w-4" />
            Chỉnh sửa
          </Button>
          <Button 
            variant="destructive" 
            size="sm"
            onClick={() => setOpen(true)}
          >
            <IconTrash className="mr-2 h-4 w-4" />
            Xóa
          </Button>
        </div>

        <div className="grid gap-6 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Thông tin cơ bản</CardTitle>
            </CardHeader>
            <CardContent className="space-y-4">
              <div>
                <div className="text-sm font-medium text-muted-foreground mb-2">Trạng thái</div>
                <div className="flex items-center gap-4">
                  <Badge className={getZoneStatusColor(currentStatus)}>
                    {formatZoneStatus(currentStatus)}
                  </Badge>
                </div>
              </div>
              <div>
                <div className="text-sm font-medium text-muted-foreground">Mô tả</div>
                <p className="mt-1">{data.description || "Không có mô tả"}</p>
              </div>
              <div>
                <div className="text-sm font-medium text-muted-foreground">Ngày tạo</div>
                <p className="mt-1">{formattedCreatedAt}</p>
              </div>
              <div>
                <div className="text-sm font-medium text-muted-foreground">Cập nhật lần cuối</div>
                <div className="mt-1">
                  <p>{relativeUpdatedAt}</p>
                  <p className="text-sm text-muted-foreground">{formattedUpdatedAt}</p>
                </div>
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>Dung lượng và Sử dụng</CardTitle>
            </CardHeader>
            <CardContent className="space-y-4">
              <div>
                <div className="text-sm font-medium text-muted-foreground">Sức chứa tối đa</div>
                <p className="mt-1 text-2xl font-semibold">{formatNumber(capacity)}</p>
              </div>
              <div>
                <div className="text-sm font-medium text-muted-foreground">Đã sử dụng</div>
                <div className="mt-1">
                  <div className="flex items-center justify-between mb-2">
                    <span className="text-2xl font-semibold">{formatNumber(occupied)}</span>
                    <Badge variant={percentage >= 90 ? "destructive" : percentage >= 70 ? "outline" : "default"}>
                      {percentage.toFixed(1)}%
                    </Badge>
                  </div>
                  <Progress
                    value={percentage}
                    className={percentage >= 90 ? "text-destructive" : undefined}
                  />
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader>
            <CardTitle>Trạng thái hoạt động</CardTitle>
            <CardDescription>
              Theo dõi trạng thái hoạt động của khu vực
            </CardDescription>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {currentStatus === ZoneStatus.Active && (
                <div className="text-green-600">
                  Khu vực này đang khả dụng và sẵn sàng lưu trữ hàng hóa.
                </div>
              )}
              {currentStatus === ZoneStatus.Inactive && (
                <div className="text-red-600">
                  Khu vực này hiện không khả dụng cho việc lưu trữ hàng hóa.
                </div>
              )}

              <div className="mt-4">
                <div className="font-medium">Tình trạng sử dụng:</div>
                <div className="mt-2">
                  {percentage >= 90 && (
                    <div className="text-red-600">
                      Khu vực đang gần đạt công suất tối đa. Nên cân nhắc di chuyển một số hàng hóa sang khu vực khác.
                    </div>
                  )}
                  {percentage >= 70 && percentage < 90 && (
                    <div className="text-yellow-600">
                      Khu vực đang sử dụng khá nhiều. Có thể cần lên kế hoạch tối ưu không gian.
                    </div>
                  )}
                  {percentage < 70 && (
                    <div className="text-green-600">
                      Khu vực đang sử dụng ở mức hợp lý.
                    </div>
                  )}
                </div>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>
    </>
  );
}
