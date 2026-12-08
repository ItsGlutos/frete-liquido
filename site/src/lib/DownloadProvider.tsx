import { useCallback, useMemo, useState, type ReactNode } from 'react';
import { DownloadContext } from './download-context';

export default function DownloadProvider({ children }: { children: ReactNode }) {
  const [requestId, setRequestId] = useState(0);
  const requestDownload = useCallback(() => setRequestId(value => value + 1), []);
  const value = useMemo(() => ({ requestId, requestDownload }), [requestId, requestDownload]);

  return <DownloadContext.Provider value={value}>{children}</DownloadContext.Provider>;
}
