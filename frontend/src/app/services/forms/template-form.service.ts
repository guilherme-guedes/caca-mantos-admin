import { Injectable } from "@angular/core";
import { FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Template } from "../../models/template";

@Injectable({
  providedIn: 'root'
})
export class TemplateFormService {

  constructor(private fb: FormBuilder) {}

  criarForm(template?: Partial<Template>): FormGroup {
    return this.fb.group({
      id: [template?.id],
      nome: [template?.nome || '', [Validators.required, Validators.minLength(3)]],
      seletoresPaginacao: [template?.seletoresPaginacao || []],
      seletoresGrupoProdutos: [template?.seletoresGrupoProdutos || []],
      seletoresTitulo: [template?.seletoresTitulo || []],
      seletoresUrl: [template?.seletoresUrl || []],
      seletoresImagem: [template?.seletoresImagem || []],
      seletoresPreco: [template?.seletoresPreco || []],
      seletoresProdutoIndisponivel: [template?.seletoresProdutoIndisponivel || []],
      seletoresSemResultados: [template?.seletoresSemResultados || []],
      seletoresSemProximaPagina: [template?.seletoresSemProximaPagina || []]
    });
  }

  atualizarForm(form: FormGroup, template: Template): void {
    form.patchValue(template);
  }
}
