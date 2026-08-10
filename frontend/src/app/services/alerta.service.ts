import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';

export type TipoAlerta = 'erro' | 'sucesso';

export interface AlertaEstado {
  visivel: boolean;
  tipo: TipoAlerta;
  titulo: string;
  mensagem: string;
  id: number;
}

@Injectable({ providedIn: 'root' })
export class AlertaService {
  private static readonly DURACAO_SUCESSO_MS = 3000;

  private contador = 0;
  private timerFechamento: ReturnType<typeof setTimeout> | null = null;
  private readonly estadoSubject = new BehaviorSubject<AlertaEstado>({
    visivel: false,
    tipo: 'erro',
    titulo: '',
    mensagem: '',
    id: 0
  });

  readonly estado$ = this.estadoSubject.asObservable();
  readonly duracaoSucessoMs = AlertaService.DURACAO_SUCESSO_MS;

  exibirErro(mensagem: string): void {
    this.limparTimer();
    this.estadoSubject.next({
      visivel: true,
      tipo: 'erro',
      titulo: 'Erro',
      mensagem: mensagem?.trim() || 'Ocorreu um erro inesperado. Tente novamente.',
      id: ++this.contador
    });
  }

  exibirErroHttp(error: unknown): void {
    this.exibirErro(this.extrairMensagem(error));
  }

  exibirSucesso(mensagem: string): void {
    this.limparTimer();
    this.estadoSubject.next({
      visivel: true,
      tipo: 'sucesso',
      titulo: 'Sucesso',
      mensagem: mensagem?.trim() || 'Operação realizada com sucesso.',
      id: ++this.contador
    });
    this.timerFechamento = setTimeout(() => this.fechar(), AlertaService.DURACAO_SUCESSO_MS);
  }

  fechar(): void {
    this.limparTimer();
    this.estadoSubject.next({
      ...this.estadoSubject.value,
      visivel: false,
      mensagem: '',
      titulo: ''
    });
  }

  private limparTimer(): void {
    if (this.timerFechamento) {
      clearTimeout(this.timerFechamento);
      this.timerFechamento = null;
    }
  }

  private extrairMensagem(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const corpo = error.error;
      const mensagemApi = corpo?.mensagem ?? corpo?.Mensagem;
      if (typeof mensagemApi === 'string' && mensagemApi.trim())
        return mensagemApi;
      if (typeof corpo === 'string' && corpo.trim())
        return corpo;
      if (error.status === 0)
        return 'Não foi possível conectar ao servidor. Verifique sua conexão.';
      if (error.message)
        return error.message;
    }
    return 'Ocorreu um erro inesperado. Tente novamente.';
  }
}
