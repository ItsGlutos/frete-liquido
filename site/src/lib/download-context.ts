import { createContext, useContext } from 'react';

export type DownloadContextValue = {
  requestId: number;
  requestDownload: () => void;
};

export const DownloadContext = createContext<DownloadContextValue | null>(null);

export function useDownload() {
  const value = useContext(DownloadContext);
  if (!value) throw new Error('useDownload precisa do DownloadProvider');
  return value;
}
