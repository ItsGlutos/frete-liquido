import containers from '../assets/photos/containers.jpg';
import dashboard from '../assets/photos/dashboard.jpg';
import warehouse from '../assets/photos/warehouse.jpg';

export type Photo = {
  src: string;
  alt: string;
  author: string;
  profile: string;
  tag: string;
};

export const PHOTOS = {
  containers: {
    src: containers,
    alt: 'Vista aérea de um terminal portuário com contêineres empilhados e guindastes.',
    author: 'Barrett Ward',
    profile: 'https://unsplash.com/@barrettward',
    tag: 'Frete'
  },
  dashboard: {
    src: dashboard,
    alt: 'Tela de notebook exibindo um painel de análise com gráficos e indicadores.',
    author: 'Luke Chesser',
    profile: 'https://unsplash.com/@lukechesser',
    tag: 'Software'
  },
  warehouse: {
    src: warehouse,
    alt: 'Armazém logístico com prateleiras de caixas e contentores amarelos.',
    author: 'Adrian Sulyok',
    profile: 'https://unsplash.com/@adriansulyok',
    tag: 'Operação'
  }
} as const satisfies Record<string, Photo>;

export const PHOTO_CREDITS = [PHOTOS.containers, PHOTOS.dashboard, PHOTOS.warehouse];
