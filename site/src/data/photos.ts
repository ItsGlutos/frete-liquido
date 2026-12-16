import containers from '../assets/photos/containers.jpg';
import containers480 from '../assets/photos/containers-480.jpg';
import containers640 from '../assets/photos/containers-640.jpg';
import containers720 from '../assets/photos/containers-720.jpg';
import containers960 from '../assets/photos/containers-960.jpg';
import dashboard from '../assets/photos/dashboard.jpg';
import dashboard480 from '../assets/photos/dashboard-480.jpg';
import dashboard640 from '../assets/photos/dashboard-640.jpg';
import dashboard720 from '../assets/photos/dashboard-720.jpg';
import dashboard960 from '../assets/photos/dashboard-960.jpg';
import warehouse from '../assets/photos/warehouse.jpg';
import warehouse480 from '../assets/photos/warehouse-480.jpg';
import warehouse640 from '../assets/photos/warehouse-640.jpg';
import warehouse720 from '../assets/photos/warehouse-720.jpg';
import warehouse960 from '../assets/photos/warehouse-960.jpg';
import { PHOTO_SIZES } from './photo-sizes';

export type Photo = {
  src: string;
  srcSet: string;
  sizes: string;
  alt: string;
  author: string;
  profile: string;
  tag: string;
};

export const PHOTOS = {
  containers: {
    src: containers,
    srcSet: `${containers480} 480w, ${containers640} 640w, ${containers720} 720w, ${containers960} 960w, ${containers} 1280w`,
    sizes: PHOTO_SIZES.containers,
    alt: 'Vista aérea de um terminal portuário com contêineres empilhados e guindastes.',
    author: 'Barrett Ward',
    profile: 'https://unsplash.com/@barrettward',
    tag: 'Frete'
  },
  dashboard: {
    src: dashboard,
    srcSet: `${dashboard480} 480w, ${dashboard640} 640w, ${dashboard720} 720w, ${dashboard960} 960w, ${dashboard} 1280w`,
    sizes: PHOTO_SIZES.dashboard,
    alt: 'Tela de notebook exibindo um painel de análise com gráficos e indicadores.',
    author: 'Luke Chesser',
    profile: 'https://unsplash.com/@lukechesser',
    tag: 'Software'
  },
  warehouse: {
    src: warehouse,
    srcSet: `${warehouse480} 480w, ${warehouse640} 640w, ${warehouse720} 720w, ${warehouse960} 960w, ${warehouse} 1280w`,
    sizes: PHOTO_SIZES.warehouse,
    alt: 'Armazém logístico com prateleiras de caixas e contentores amarelos.',
    author: 'Adrian Sulyok',
    profile: 'https://unsplash.com/@adriansulyok',
    tag: 'Operação'
  }
} as const satisfies Record<string, Photo>;

export const PHOTO_CREDITS = [PHOTOS.containers, PHOTOS.dashboard, PHOTOS.warehouse];
