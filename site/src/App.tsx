import DownloadProvider from './lib/DownloadProvider';
import SiteHeader from './components/SiteHeader';
import EditorialHero from './components/EditorialHero';
import Manifesto from './components/Manifesto';
import UseCases from './components/UseCases';
import Mechanism from './sections/Mechanism';
import Demo from './components/Demo';
import Horizon from './sections/Horizon';
import Proof from './sections/Proof';
import Transparency from './sections/Transparency';
import DesktopApp from './components/DesktopApp';
import DownloadBand from './components/DownloadBand';
import ContactBand from './components/ContactBand';
import SiteFooter from './components/SiteFooter';

export default function App() {
  return (
    <DownloadProvider>
      <a className="skip" href="#conteudo">
        Ir para o conteúdo
      </a>
      <SiteHeader />
      <main id="conteudo" tabIndex={-1}>
        <EditorialHero />
        <Manifesto />
        <UseCases />
        <Mechanism />
        <Demo />
        <Horizon />
        <Proof />
        <Transparency />
        <DesktopApp />
        <DownloadBand />
        <ContactBand />
      </main>
      <SiteFooter />
    </DownloadProvider>
  );
}
