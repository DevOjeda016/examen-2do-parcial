import { Routes } from '@angular/router';
import { Inicio } from './features/inicio/inicio';
import { ListadoProductos } from './features/productos/listado-productos/listado-productos';
import { DetalleProducto } from './features/productos/detalle-producto/detalle-producto';
import { Contacto } from './features/contacto/contacto';

export const routes: Routes = [
  { path: '', component: Inicio },
  { path: 'productos', component: ListadoProductos },
  { path: 'productos/:id', component: DetalleProducto },
  { path: 'contacto', component: Contacto },
  { path: '**', redirectTo: '' }
];
