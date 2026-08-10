import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize, Subject, takeUntil } from 'rxjs';
import { IColunaTabela, TabelaDinamicaComponent } from '../../../shared/components/tabela-dinamica/tabela-dinamica.component';
import { Template } from '../../../models/template';
import { TemplateTableService } from '../../../services/tables/template-table.service';
import { TemplateService } from '../../../services/api/template.service';
import { TemplateMapperService } from '../../../services/mappers/template-mapper.service';
import { PaginaMapperService } from '../../../services/mappers/pagina-mapper.service';
import { PaginacaoComponent } from '../../../shared/components/paginacao/paginacao.component';
import { Pagina } from '../../../models/dto/pagina';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-listagem-templates',
  imports: [CommonModule, ReactiveFormsModule, TabelaDinamicaComponent, PaginacaoComponent],
  templateUrl: './listagem-templates.component.html',
  styleUrl: './listagem-templates.component.css'
})
export class ListagemTemplatesComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private TAMANHO_PAGINA = 10;
  carregando = true;
  formGroup: FormGroup;
  campos: IColunaTabela[] = [];
  templates: Template[] = [];
  paginacao: Pagina<Template> = new Pagina<Template>();

  constructor(
    private formBuilder: FormBuilder,
    private readonly router: Router,
    private readonly tableService: TemplateTableService,
    private readonly templateService: TemplateService,
    private readonly mapper: TemplateMapperService,
    private readonly mapperPagina: PaginaMapperService,
    private readonly alerta: AlertaService) {
    this.formGroup = this.formBuilder.group({});
  }

  ngOnInit(): void {
    this.campos = this.tableService.criarColunasTabelaCompleta();
    this.consultar(1);
  }

  private consultar(pagina: number) {
    this.carregando = true;
    this.templateService.consultar(pagina, this.TAMANHO_PAGINA)
      .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: dados => {
          this.paginacao = this.mapperPagina.paraModelosPaginados(dados, this.mapper.paraModelos);
          this.templates = this.paginacao.itens;
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  onSubmit() {
    this.consultar(1);
  }

  adicionar() {
    this.router.navigate(['/templates/novo-template']);
  }

  editar(template: Template) {
    this.router.navigate([`/templates/${template.id}`]);
  }

  remover(template: Template) {
    if (!confirm(`Deseja realmente excluir o template ${template.nome}?`)) return;
    this.templateService.deletar(template.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.alerta.exibirSucesso(`Template "${template.nome}" excluído com sucesso.`);
          this.consultar(this.paginacao.paginaAtual || 1);
        },
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  onPageChanged(pagina: number) {
    this.consultar(pagina);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
