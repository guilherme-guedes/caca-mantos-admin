import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { finalize, Subject, takeUntil } from 'rxjs';
import { FormTemplateComponent } from '../components/form-template/form-template.component';
import { Template } from '../../../models/template';
import { TemplateService } from '../../../services/api/template.service';
import { TemplateMapperService } from '../../../services/mappers/template-mapper.service';
import { AlertaService } from '../../../services/alerta.service';

@Component({
  selector: 'app-novo-template',
  imports: [FormTemplateComponent],
  templateUrl: './novo-template.component.html',
  styleUrl: './novo-template.component.css'
})
export class NovoTemplateComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  salvando = false;

  constructor(
    private readonly router: Router,
    private readonly templateService: TemplateService,
    private readonly mapper: TemplateMapperService,
    private readonly alerta: AlertaService) {}

  ngOnInit(): void {}

  salvar(template: Template) {
    this.salvando = true;
    this.templateService.criar(this.mapper.paraRequest(template))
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
