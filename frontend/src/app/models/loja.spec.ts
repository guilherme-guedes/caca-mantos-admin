import { Loja } from './loja';
import { TimeResumido } from './dto/time-resumido';

describe('Loja', () => {
  it('should create an instance', () => {
      const times: TimeResumido[] = [
        { id: '1', identificador: 'fluminense-rj' },
        { id: '2', identificador: 'botafogo-rj' },
        { id: '3', identificador: 'vasco-rj' },
        { id: '4', identificador: 'flamengo-rj' }
      ];
      const loja: Loja = {
        id: '1',
        nome: 'Memórias do Esporte',
        identificador: 'memorias-do-esporte',
        times,
        templates: [],
        parceira: true,
        ativa: true
      };

      expect(loja.id).toBe('1');
      expect(loja.nome).toBe('Memórias do Esporte');
      expect(loja.identificador).toBe('memorias-do-esporte');
      expect(loja.times.map(t => t.identificador)).toContain('fluminense-rj');
      expect(loja.times.map(t => t.identificador)).toContain('botafogo-rj');
      expect(loja.times.map(t => t.identificador)).toContain('vasco-rj');
      expect(loja.times.map(t => t.identificador)).toContain('flamengo-rj');
      expect(loja.templates).toEqual([]);
      expect(loja.parceira).toBeTrue();
      expect(loja.ativa).toBeTrue();
  });
});
