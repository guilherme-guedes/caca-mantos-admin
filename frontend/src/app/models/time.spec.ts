import { Time } from './time';
import { TimeResumido } from './dto/time-resumido';

describe('Time', () => {
  it('should create an instance', () => {
    const homonimos: TimeResumido[] = [
      { id: '2', identificador: 'fluminense-feira' },
      { id: '3', identificador: 'fluminense-joinville' }
    ];
    const time: Time = {
      id: '1',
      nome: 'Fluminense',
      identificador: 'fluminense-rj',
      nomeBusca: 'Fluminense',
      destaque: true,
      ativo: true,
      principal: true,
      termos: [],
      homonimos,
      timePrincipal: null
    };

    expect(time.id).toBe('1');
    expect(time.nome).toBe('Fluminense');
    expect(time.identificador).toBe('fluminense-rj');
    expect(time.nomeBusca).toBe('Fluminense');
    expect(time.destaque).toBeTrue();
    expect(time.ativo).toBeTrue();
    expect(time.principal).toBeTrue();
    expect(time.termos).toEqual([]);
    expect(time.homonimos.map(h => h.identificador)).toContain('fluminense-feira');
    expect(time.timePrincipal).toBeNull();
  });
});
