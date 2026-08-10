import { TipoSeletor } from "./tipo-seletor";

export interface Seletor {
  tipo: TipoSeletor;
  expressao: string;
  prioridade: number;
}
