import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize, Subject, takeUntil } from 'rxjs';
import { FormTemplateComponent } from '../components/form-template/form-template.component';
import { Template } from '../../../models/template';
import { TemplateService } from '../../../services/api/template.service';
import { TemplateMapperService } from '../../../services/mappers/template-mapper.service';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-edicao-template',
  imports: [CommonModule, FormTemplateComponent],
  templateUrl: './edicao-template.component.html',
  styleUrl: './edicao-template.component.css'
})
export class EdicaoTemplateComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  template: Template | null = null;
  carregando = false;
  salvando = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private readonly templateService: TemplateService,
    private readonly mapper: TemplateMapperService,
    private readonly alerta: AlertaService) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.params['id']);
    if (!id) {
      this.router.navigate(['/templates']);
      return;
    }
    this.carregando = true;
    this.templateService.obter(id)
      .pipe(takeUntil(this.destroy$), finalize(() => this.carregando = false))
      .subscribe({
        next: dados => this.template = this.mapper.paraModelo(dados),
        error: error => {
          this.alerta.exibirErroHttp(error);
          this.router.navigate(['/templates']);
        }
      });
  }

  salvar(template: Template) {
    if (!this.template?.id) return;
    this.salvando = true;
    this.templateService.atualizar(this.template.id, this.mapper.paraRequest(template))
      .pipe(takeUntil(this.destroy$), finalize(() => this.salvando = false))
      .subscribe({
        next: () => this.router.navigate(['/templates']),
        error: error => this.alerta.exibirErroHttp(error)
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
