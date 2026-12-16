export const PHOTO_SIZES = {
  containers:
    '(max-width: 700px) calc(100vw - 40px), (max-width: 980px) calc(100vw - 48px), (max-width: 1100px) calc(100vw - 96px), (max-width: 1699px) 500px, (max-width: 2399px) 583px, 667px',
  dashboard:
    '(max-width: 700px) calc(100vw - 40px), (max-width: 980px) calc(50vw - 24px), (max-width: 1100px) calc(50vw - 48px), (max-width: 1699px) 300px, (max-width: 2399px) 350px, 400px',
  warehouse:
    '(max-width: 700px) calc(100vw - 40px), (max-width: 980px) calc(100vw - 48px), (max-width: 1699px) 467px, (max-width: 2399px) 550px, 633px'
} as const;
