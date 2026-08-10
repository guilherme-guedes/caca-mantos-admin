export interface SalvarTimeRequest {
  nome: string;
  identificador: string;
  nomeBusca: string;
  termos: string[];
  destaque: boolean;
  ativo: boolean;
  principal: boolean;
  homonimos: string[];
  timePrincipal: string;
}
