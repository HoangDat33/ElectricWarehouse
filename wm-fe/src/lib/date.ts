export function formatDateTime(dateString: string | null | undefined, includeSeconds = false): string {
  try {
    if (!dateString) return 'Không có dữ liệu';

    const date = new Date(dateString);
    if (isNaN(date.getTime())) return 'Không có dữ liệu';

    return new Intl.DateTimeFormat('vi-VN', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: includeSeconds ? '2-digit' : undefined,
      hour12: false
    }).format(date);
  } catch (error) {
    console.error('Error formatting date:', error);
    return 'Không có dữ liệu';
  }
}

export function formatDate(dateString: string | null | undefined): string {
  try {
    if (!dateString) return 'Không có dữ liệu';

    const date = new Date(dateString);
    if (isNaN(date.getTime())) return 'Không có dữ liệu';

    return new Intl.DateTimeFormat('vi-VN', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit'
    }).format(date);
  } catch (error) {
    console.error('Error formatting date:', error);
    return 'Không có dữ liệu';
  }
}

export function getRelativeTime(dateString: string | null | undefined): string {
  try {
    if (!dateString) return 'Không có dữ liệu';

    const date = new Date(dateString);
    if (isNaN(date.getTime())) return 'Không có dữ liệu';

    const rtf = new Intl.RelativeTimeFormat('vi', { numeric: 'auto' });
    const now = new Date();
    const diffInSeconds = (date.getTime() - now.getTime()) / 1000;
    const diffInMinutes = diffInSeconds / 60;
    const diffInHours = diffInMinutes / 60;
    const diffInDays = diffInHours / 24;

    if (Math.abs(diffInSeconds) < 60) {
      return rtf.format(Math.round(diffInSeconds), 'second');
    } else if (Math.abs(diffInMinutes) < 60) {
      return rtf.format(Math.round(diffInMinutes), 'minute');
    } else if (Math.abs(diffInHours) < 24) {
      return rtf.format(Math.round(diffInHours), 'hour');
    } else if (Math.abs(diffInDays) < 7) {
      return rtf.format(Math.round(diffInDays), 'day');
    } else {
      return formatDateTime(dateString);
    }
  } catch (error) {
    console.error('Error getting relative time:', error);
    return 'Không có dữ liệu';
  }
}
