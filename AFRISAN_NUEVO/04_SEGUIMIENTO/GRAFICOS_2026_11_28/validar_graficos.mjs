// Módulo de gráficos propio (D-51, 28/11/2026), en reemplazo de Power BI: API real + PostgreSQL embebido con los
// scripts 05 y 07 a 12. No usa Supabase. Arma un recorrido conocido (tres OT, dos gases, dos empresas, una incidencia
// y dos valoraciones) y compara cada indicador y gráfico de GET /api/v1/graficos con el valor esperado.
// Uso (desde la raíz del repositorio, después de compilar):
//   node AFRISAN_NUEVO/04_SEGUIMIENTO/GRAFICOS_2026_11_28/validar_graficos.mjs
// Con --mantener, la API queda encendida en http://localhost:5181 para revisar la web en el navegador (Ctrl+C la detiene).
import fs from 'node:fs/promises';
import path from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
import {spawn} from 'node:child_process';
import {randomBytes,randomUUID,createHmac} from 'node:crypto';
import {deflateSync} from 'node:zlib';

const directory=path.dirname(fileURLToPath(import.meta.url));
const root=path.resolve(directory,'../../..');
const mantener=process.argv.includes('--mantener');
const modules=path.join(root,'.local/validacion_sql_contexto/node_modules/@electric-sql');
const {PGlite}=await import(pathToFileURL(path.join(modules,'pglite/dist/index.js')));
const {PGLiteSocketServer}=await import(pathToFileURL(path.join(modules,'pglite-socket/dist/index.js')));
const db=await PGlite.create();
const socket=new PGLiteSocketServer({db,host:'127.0.0.1',port:55432,maxConnections:1});
const dll=process.env.AFRISAN_API_DLL||path.join(root,'AFRISAN_NUEVO/03_CODIGO/Afrisan.Nuevo.Api/bin/Debug/net8.0/Afrisan.Nuevo.Api.dll');
const puerto=5181;
const base=`http://localhost:${puerto}/api/v1/`;
const checks=[];
const report={fecha_utc:new Date().toISOString(),tipo:'API .NET 8 + PostgreSQL embebido (05, 07 a 12): módulo de gráficos D-51',comprobaciones:checks};
const profile=path.join(root,'.local/perfil-pruebas-'+randomUUID());await fs.mkdir(profile,{recursive:true});
const jwtKey=randomBytes(64);
const environment={...process.env,APPDATA:profile,LOCALAPPDATA:profile,Logging__EventLog__LogLevel__Default:'None',ASPNETCORE_ENVIRONMENT:'Development',ASPNETCORE_URLS:`http://localhost:${puerto}`,
 ConnectionStrings__AfrisanRuntime:'Host=127.0.0.1;Port=55432;Database=postgres;Username=afrisan_api;Password=prueba-local;SSL Mode=Disable;Pooling=false',
 Persistencia__Modo:'PostgreSQL',Persistencia__PruebasLocales:'true',Persistencia__JwtKey:jwtKey.toString('base64'),
 Persistencia__FotosPath:path.join(root,'.local/evidencias-prueba-'+randomUUID())};
let processApi,logs='';
const delay=ms=>new Promise(r=>setTimeout(r,ms));
function check(ok,name){checks.push({resultado:ok?'OK':'FALLO',comprobacion:name});if(!ok)throw Error(name);console.log('OK:',name);}
function child(args=[]){const p=spawn('dotnet',[dll,...args],{cwd:root,env:environment,windowsHide:true,stdio:['pipe','pipe','pipe']});p.stdout.on('data',x=>logs+=x);p.stderr.on('data',x=>logs+=x);return p;}
async function stop(){if(processApi&&processApi.exitCode===null){const exited=new Promise(r=>processApi.once('exit',r));processApi.kill();await exited;}processApi=null;}
async function start(){processApi=child();for(let i=0;i<150;i++){if(processApi.exitCode!==null)throw Error('API no inició: '+logs.slice(-4000));try{if((await fetch(`http://localhost:${puerto}/health/ready`)).ok)return;}catch{}await delay(100);}throw Error('API sin respuesta');}
async function http(route,token,body,method=body===undefined?'GET':'POST'){
 const r=await fetch(base+route,{method,headers:{...(token?{Authorization:'Bearer '+token}:{}),...(body===undefined?{}:{'Content-Type':'application/json'})},body:body===undefined?undefined:JSON.stringify(body)});
 const text=await r.text();let result;try{result=JSON.parse(text);}catch{result=text;}
 return {status:r.status,result,headers:r.headers};
}
async function api(route,token,body,method=body===undefined?'GET':'POST',expected){
 const {status,result}=await http(route,token,body,method);
 if(expected!==undefined){check(status===expected,`${method} ${route.replace(/[0-9a-f-]{36}/g,'{id}')}: HTTP ${expected}`+(status===expected?'':` (recibido ${status}: ${JSON.stringify(result).slice(0,200)})`));return result;}
 if(status<200||status>299)throw Error(`${method} ${route}: ${status} ${JSON.stringify(result)}`);return result;
}
function png(color){const crc=b=>{let n=0xffffffff;for(const x of b){n^=x;for(let i=0;i<8;i++)n=n&1?(n>>>1)^0xedb88320:n>>>1;}return(n^0xffffffff)>>>0;};const chunk=(name,data)=>{const b=Buffer.concat([Buffer.from(name),data]);const out=Buffer.alloc(data.length+12);out.writeUInt32BE(data.length);b.copy(out,4);out.writeUInt32BE(crc(b),out.length-4);return out;};const ihdr=Buffer.alloc(13);ihdr.writeUInt32BE(1);ihdr.writeUInt32BE(1,4);ihdr[8]=8;ihdr[9]=2;return Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',ihdr),chunk('IDAT',deflateSync(Buffer.from([0,color,20,30]))),chunk('IEND',Buffer.alloc(0))]).toString('base64');}
const foto=color=>({id:randomUUID(),nombre:`pesaje-${color}.png`,contentType:'image/png',base64:png(color)});
const password=process.env.AFRISAN_PRUEBA_CLAVE||'Solo-Pruebas-2026-'+randomUUID();
const login=async email=>(await api('sesiones',null,{email,password})).token;
const hoyChile=()=>new Intl.DateTimeFormat('en-CA',{timeZone:'America/Santiago'}).format(new Date());
const masDias=(fecha,n)=>{const d=new Date(fecha+'T12:00:00Z');d.setUTCDate(d.getUTCDate()+n);return d.toISOString().slice(0,10);};
const cerca=(a,b)=>Math.abs(Number(a)-Number(b))<1e-6;
const grupos=lista=>Object.fromEntries(lista.map(g=>[g.nombre,Number(g.valor)]));
const igual=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
const contar=valores=>valores.reduce((m,v)=>(m[v]=(m[v]??0)+1,m),{});
const ordenar=o=>Object.fromEntries(Object.entries(o).sort(([a],[b])=>a.localeCompare(b)));
// Firma un JWT HS256 con la clave de esta API, para reproducir un token antiguo de Power BI.
const firmar=claims=>{const b64=x=>Buffer.from(JSON.stringify(x)).toString('base64url');const cuerpo=b64({alg:'HS256',typ:'JWT'})+'.'+b64(claims);return cuerpo+'.'+createHmac('sha256',jwtKey).update(cuerpo).digest('base64url');};

try{
 for(const script of ['05_Crear_Afrisan_Sin_Emisiones','07_Habilitar_Persistencia','08_Rectificacion_Pesajes','09_Mantenedores_Bajas','10_Costos_Limites','11_Devolucion_Anulacion_Recarga','12_Codigos_Fotos_Pedido'])
  await db.exec(await fs.readFile(path.join(root,`AFRISAN_NUEVO/02_BASE_DATOS/${script}.sql`),'utf8'));
 check(true,'Los scripts 05 y 07 a 12 se aplican en orden sobre una base vacía (no hay migración nueva para los gráficos)');
 await db.exec("ALTER ROLE afrisan_api LOGIN PASSWORD 'prueba-local'");
 await db.exec('SET ROLE afrisan_api');
 await socket.start();
 const bootstrap=child(['--crear-administrador']);bootstrap.stdin.end('Prueba\nAdministrador\nadmin@example.invalid\n'+password+'\n'+password+'\n');
 if(await new Promise(r=>bootstrap.once('exit',r))!==0)throw Error('Bootstrap falló: '+logs.slice(-4000));
 await start();
 const admin=await login('admin@example.invalid');
 for(const rol of ['Bodega','Autorizador','Tecnico','Jefatura'])await api('usuarios',admin,{nombre:'Prueba',apellido:rol,correo:rol.toLowerCase()+'@example.invalid',rol,password});
 const bodega=await login('bodega@example.invalid'),autorizador=await login('autorizador@example.invalid'),tecnico=await login('tecnico@example.invalid'),jefatura=await login('jefatura@example.invalid');
 const tokens={Administrador:admin,Bodega:bodega,Autorizador:autorizador,Jefatura:jefatura,Tecnico:tecnico};

 // Catálogo: dos empresas con una sucursal cada una y dos gases.
 const norte=await api('clientes',admin,{rut:'76000008-6',nombre:'Cliente Norte (prueba)'});
 const sur=await api('clientes',admin,{rut:'76000009-4',nombre:'Cliente Sur (prueba)'});
 const sNorte=await api('sucursales',admin,{clienteId:norte.id,nombre:'Sucursal Norte',direccion:'Dirección de prueba 1'});
 const sSur=await api('sucursales',admin,{clienteId:sur.id,nombre:'Sucursal Sur',direccion:'Dirección de prueba 2'});
 const gasA=await api('refrigerantes',bodega,{codigo:'GAS-A',nombre:'Gas de prueba A'});
 const gasB=await api('refrigerantes',bodega,{codigo:'GAS-B',nombre:'Gas de prueba B'});
 const alta=(gas,ubicacion,sucursal,peso,f)=>({ubicacionInicial:ubicacion,sucursalId:ubicacion==='Sucursal'?sucursal.id:null,refrigeranteId:gas.id,capacidadGr:10000,taraGr:1000,pesoInicialGr:peso,foto:f});
 const llenoA=await api('cilindros',bodega,alta(gasA,'Bodega',null,6000,foto(1)));
 const llenoB=await api('cilindros',bodega,alta(gasB,'Bodega',null,4000,foto(2)));
 const retB=await api('cilindros',bodega,alta(gasB,'Sucursal',sSur,2000,foto(3)));
 const sinPesaje=await api('cilindros',bodega,alta(gasA,'Bodega',null,null,null));
 check(sinPesaje.estado==='PendientePesaje','Hay un cilindro sin pesaje para el indicador «sin pesaje»');

 const pedido=(sucursal,gas,gramos,retirar=[])=>({idOperacion:randomUUID(),sucursalId:sucursal.id,sucursal:sucursal.nombre,direccion:sucursal.direccion,descripcion:'Prueba de gráficos',
  tecnicoEmail:'tecnico@example.invalid',detalle:[{refrigeranteId:gas.id,grSolicitados:gramos,grAutorizados:gramos}],cilindrosARetirar:retirar,
  solicitante:'Jefe de local (prueba)',prioridad:'Normal',fechaProgramada:hoyChile()});
 const inst=await api('entorno');
 async function operar(ot,instalado,pesoSalida,pesoInstalado,retirado,pesoRetirado){
  const r=`ordenes-trabajo/${ot.id}`;
  await api(r+'/entregas',tecnico,{idOperacion:randomUUID(),codigo:instalado.codigo,pesoBrutoGr:pesoSalida,foto:foto(10)});
  const id=randomUUID();
  let op=await api(r+'/operaciones',tecnico,{id,instancia:inst.instancia,version:0,tipo:retirado?'Reemplazo':'Agregado',codigoInstalado:instalado.codigo,pesoInstaladoGr:pesoInstalado,
   ...(retirado?{codigoRetirado:retirado.codigo,pesoRetiradoGr:pesoRetirado}:{})},'PUT');
  if(retirado)op=await api(r+`/operaciones/${id}/fotos`,tecnico,{...foto(20),grupo:'Retirado',version:op.version});
  op=await api(r+`/operaciones/${id}/fotos`,tecnico,{...foto(30),grupo:'Instalado',version:op.version});
  op=await api(r+`/operaciones/${id}/confirmar?version=${op.version}`,tecnico,undefined,'POST');
  check(op.estado==='Registrada',`La operación de ${ot.codigo} queda registrada`);
  return id;
 }
 // OT 1 (Norte, GAS-A, 5 kg): agregado de 4,95 kg netos y cierre por los tres roles.
 const ot1=await api('ordenes-trabajo',autorizador,pedido(sNorte,gasA,5000));
 const op1=await operar(ot1,llenoA,6000,5950);
 const r1=`ordenes-trabajo/${ot1.id}`;
 await api(r1+'/termino-tecnico',tecnico,{observacion:'Prueba de gráficos'});
 await api(r1+'/aprobar-bodega',bodega,{confirmoRevision:true,observacion:'Prueba de gráficos'});
 await api(r1+'/revision-autorizador',autorizador,{confirmoRevision:true,observacion:'Prueba de gráficos'});
 check((await api(r1+'/cerrar',autorizador,undefined,'POST')).estado==='Cerrada','La OT 1 se cierra');
 // OT 2 (Sur, GAS-B, 3 kg): reemplazo de 2,95 kg netos sin recepción del retirado, con una incidencia abierta.
 const ot2=await api('ordenes-trabajo',autorizador,pedido(sSur,gasB,3000,[retB.codigo]));
 const op2=await operar(ot2,llenoB,4000,3950,retB,1950);
 await api(`ordenes-trabajo/${ot2.id}/incidencias`,tecnico,{id:randomUUID(),tipo:'Incidencia',motivo:'Válvula con fuga leve (prueba)'});
 // OT 3 (Norte, GAS-A, 2 kg): anulada; no suma kilos solicitados ni cuenta como abierta.
 const ot3=await api('ordenes-trabajo',autorizador,pedido(sNorte,gasA,2000));
 check((await api(`ordenes-trabajo/${ot3.id}/anular`,autorizador,{motivo:'Pedido duplicado (prueba)'})).estado==='Anulada','La OT 3 queda anulada');

 // Valoraciones: GAS-A en CLP (10 por gramo) y GAS-B en USD (0,02 por gramo a 950 CLP).
 const hoy=hoyChile();
 const precioA=await api('costos/precios',admin,{solicitudId:randomUUID(),refrigeranteId:gasA.id,precioPorGramo:10,moneda:'CLP',vigenteDesde:hoy});
 const precioB=await api('costos/precios',admin,{solicitudId:randomUUID(),refrigeranteId:gasB.id,precioPorGramo:0.02,moneda:'USD',vigenteDesde:hoy});
 const cambio=await api('costos/cambios',admin,{solicitudId:randomUUID(),moneda:'USD',clpPorUnidad:950,fechaValor:hoy});
 await api('costos',admin,{solicitudId:randomUUID(),operacionId:op1,precioId:precioA.id,gramos:4950});
 await api('costos',admin,{solicitudId:randomUUID(),operacionId:op2,precioId:precioB.id,gramos:2950,cambioId:cambio.id});
 check(true,'Se registran dos precios, un valor de cambio y dos valoraciones');

 // Acceso: solo Administrador y Jefatura; sin sesión, 401.
 for(const [rol,esperado] of [['Administrador',200],['Jefatura',200],['Bodega',403],['Autorizador',403],['Tecnico',403]]){
  const {status,headers}=await http('graficos',tokens[rol]);
  check(status===esperado,`${rol} GET /graficos responde ${esperado}`+(status===esperado?'':` (recibido ${status})`));
  if(status===200)check(headers.get('cache-control')==='no-store','La respuesta de los gráficos no se guarda en caché');
 }
 check((await http('graficos',null)).status===401,'Sin sesión, GET /graficos responde 401');

 const g=await api('graficos',jefatura);
 const i=g.indicadores;
 check(g.desde===masDias(hoy,-29)&&g.hasta===hoy,'Sin fechas, el período son los últimos 30 días hasta hoy en Chile');
 check(i.cilindros===4&&i.sinPesaje===1,'Cilindros al corte: 4, con 1 sin pesaje');
 check(i.ordenesAbiertas===1&&i.ordenesCerradas===1&&i.ordenesAnuladas===1,'OT del período: 1 abierta, 1 cerrada y 1 anulada (la anulada no cuenta como abierta, D-44)');
 check(cerca(i.kgInstalados,7.9),`Kg instalados en el período: 4,95 + 2,95 = 7,9 (recibido ${i.kgInstalados})`);
 check(i.retiradosPendientes===1,'Retirados pendientes de recepción: 1 (el reemplazo de la OT 2)');
 check(i.incidencias===1&&i.incidenciasAbiertas===1,'Incidencias del período: 1 registrada y abierta');
 check(cerca(i.costoClp,105550),`Costo CLP: 4.950 g × 10 + 2.950 g × 0,02 × 950 = 105.550 (recibido ${i.costoClp})`);
 check(cerca(i.kgValorados,7.9)&&i.operacionesValoradas===2&&i.valoracionesSinConversion===0,'Valoración: 7,9 kg en 2 operaciones, todas con conversión a CLP');

 // Inventario al corte: se compara con el listado de cilindros que entrega la API.
 const cilindros=await api('cilindros',bodega);
 check(igual(ordenar(grupos(g.inventarioPorEstado)),ordenar(contar(cilindros.map(c=>c.estado)))),'Cilindros por estado coincide con el listado de cilindros');
 check(igual(ordenar(grupos(g.inventarioPorUbicacion)),ordenar(contar(cilindros.map(c=>c.ubicacion)))),'Cilindros por ubicación coincide con el listado de cilindros');
 check(igual(ordenar(grupos(g.inventarioPorRefrigerante)),{'GAS-A':2,'GAS-B':2}),'Cilindros por refrigerante: 2 de GAS-A y 2 de GAS-B');

 const ordenes=await api('ordenes-trabajo',autorizador);
 check(igual(ordenar(grupos(g.ordenesPorEstado)),ordenar(contar(ordenes.map(o=>o.estado)))),'OT por estado coincide con el listado de OT');
 check(igual(grupos(g.ordenesPorSucursal),{'Sucursal Norte':2,'Sucursal Sur':1})&&g.ordenesPorSucursal[0].nombre==='Sucursal Norte','OT por sucursal: Norte 2 y Sur 1, de mayor a menor');
 check(igual(grupos(g.ordenesPorTecnico),{'Prueba Tecnico':3}),'OT por técnico: 3 del técnico de prueba');

 const kg=Object.fromEntries(g.kgPorRefrigerante.map(x=>[x.refrigerante,[x.kgSolicitados,x.kgAutorizados,x.kgInstalados].map(Number)]));
 check(igual(kg,{'GAS-A':[5,5,4.95],'GAS-B':[3,3,2.95]}),'Kg por refrigerante: solicitados y autorizados sin la OT anulada, e instalados');
 check(igual(g.costoPorRefrigerante.map(x=>[x.nombre,Number(x.valor)]),[['GAS-B',56050],['GAS-A',49500]]),'Costo CLP por refrigerante, de mayor a menor');

 check(g.porDia.length===1&&g.porDia[0].dia===hoy,'La serie diaria trae solo el día con registros');
 const d=g.porDia[0];
 check(cerca(d.kgInstalados,7.9)&&d.ordenesCreadas===3&&d.incidencias===1&&cerca(d.costoClp,105550),'El día de hoy suma 7,9 kg, 3 OT creadas, 1 incidencia y 105.550 CLP');

 const consumo=g.consumoPorSucursal.filter(x=>x.periodo==='Mes').map(x=>[x.sucursal,x.cliente,Number(x.kgInstalados),Number(x.kgSolicitados)]);
 check(igual(consumo,[['Sucursal Norte','Cliente Norte (prueba)',4.95,5],['Sucursal Sur','Cliente Sur (prueba)',2.95,3]]),'Consumo por sucursal del mes (D-45): instalado y solicitado por empresa, sin la OT anulada');
 check(g.consumoPorSucursal.filter(x=>x.periodo==='Semana').length===2,'El consumo también viene por semana');
 check(g.sucursales.length===2&&g.refrigerantes.length===2&&g.tecnicos.length===1,'Opciones de filtro: 2 sucursales, 2 gases y 1 técnico');

 // Filtros: todos los gráficos usan el mismo recorte.
 const fSur=(await api(`graficos?sucursalId=${sSur.id}`,jefatura)).indicadores;
 check(fSur.ordenesAbiertas===1&&fSur.ordenesCerradas===0&&fSur.ordenesAnuladas===0&&cerca(fSur.kgInstalados,2.95)&&cerca(fSur.costoClp,56050)&&fSur.incidencias===1,'Filtro Sucursal Sur: 1 OT abierta, 2,95 kg, 56.050 CLP y 1 incidencia');
 const fA=await api(`graficos?refrigeranteId=${gasA.id}`,jefatura);
 check(fA.indicadores.ordenesCerradas===1&&fA.indicadores.ordenesAnuladas===1&&fA.indicadores.ordenesAbiertas===0&&cerca(fA.indicadores.kgInstalados,4.95)&&cerca(fA.indicadores.costoClp,49500)&&fA.indicadores.incidencias===0,'Filtro GAS-A: OT 1 cerrada y OT 3 anulada, 4,95 kg y 49.500 CLP, sin incidencias');
 check(fA.indicadores.cilindros===2&&igual(grupos(fA.inventarioPorRefrigerante),{'GAS-A':2}),'Filtro GAS-A: el inventario muestra solo sus 2 cilindros');
 // En el inventario, el filtro de técnico es el custodio actual del cilindro (la misma regla de la vista anterior).
 const fT=(await api(`graficos?tecnicoId=${g.tecnicos[0].id}`,jefatura)).indicadores;
 const sinInventario=({cilindros,sinPesaje,...resto})=>resto;
 check(igual(sinInventario(fT),sinInventario(i)),'Filtro por el único técnico: los mismos indicadores de OT, kilos, incidencias y costos');
 check(fT.cilindros===cilindros.filter(c=>c.ubicacion==='Tecnico').length,`Con el filtro de técnico, el inventario cuenta solo los cilindros bajo su custodia (${fT.cilindros})`);
 const pasado=(await api(`graficos?desde=${masDias(hoy,-400)}&hasta=${masDias(hoy,-370)}`,jefatura));
 check(pasado.indicadores.ordenesAbiertas+pasado.indicadores.ordenesCerradas+pasado.indicadores.ordenesAnuladas===0&&cerca(pasado.indicadores.kgInstalados,0)&&pasado.porDia.length===0&&pasado.indicadores.cilindros===4,'Un período sin actividad da ceros, pero el inventario al corte sigue en 4');
 await api(`graficos?desde=${hoy}&hasta=${masDias(hoy,-1)}`,jefatura,undefined,'GET',400);
 await api('graficos?sucursalId=0',jefatura,undefined,'GET',400);
 check((await api('graficos',admin)).indicadores.cilindros===4,'Administrador ve los mismos datos');

 // Power BI retirado: sus rutas ya no existen y un token antiguo de 30 días se rechaza aunque esté vigente.
 for(const [metodo,ruta] of [['GET','power-bi/tablas'],['GET','power-bi/tablas/inventario'],['POST','power-bi/token'],['POST','power-bi/proyecto-conectado'],['GET','power-bi/resumen'],['GET','power-bi/paquete'],['GET','power-bi/demo/configuracion']])
  check((await http(ruta,jefatura,undefined,metodo)).status===404,`${metodo} /${ruta} ya no existe (404)`);
 const claims=JSON.parse(Buffer.from(jefatura.split('.')[1],'base64url').toString());
 check((await http('refrigerantes',firmar({...claims,alcance:'powerbi',exp:Math.floor(Date.now()/1000)+30*86400}))).status===401,'Un token de Power BI vigente y bien firmado se rechaza (401)');
 check((await http('refrigerantes',firmar({...claims,exp:Math.floor(Date.now()/1000)+3600}))).status===200,'Control: el mismo token sin el alcance de Power BI entra (200)');

 // Diagnóstico por consola, sin HTTP.
 const verificar=child(['--verificar-graficos']);let salida='';verificar.stdout.on('data',x=>salida+=x);
 const codigo=await new Promise(r=>verificar.once('exit',r));
 const linea=salida.split('\n').find(l=>l.startsWith('{'));
 const diag=linea?JSON.parse(linea):{};
 check(codigo===0&&diag.estado==='CORRECTO'&&diag.soloLectura===true&&cerca(diag.Indicadores?.KgInstalados,7.9),'--verificar-graficos consulta como Administrador y responde CORRECTO con 7,9 kg');
 report.estado='CORRECTO';
 if(mantener){
  console.log(`\nAPI encendida en http://localhost:${puerto} con los datos de prueba. Cuentas: jefatura@example.invalid y admin@example.invalid. Ctrl+C para terminar.`);
  await new Promise(r=>process.once('SIGINT',r));
 }
}catch(error){report.estado='FALLO';report.error=error.message;console.error(error.message);if(process.env.AFRISAN_LOGS)console.error(logs.slice(-6000));process.exitCode=1;}
finally{
 await stop();await socket.stop();await db.close();
 report.cantidad_comprobaciones=checks.length;
 // Con AFRISAN_CARPETA_RESULTADOS el informe va a esa carpeta y no reemplaza la evidencia de esta carpeta fechada.
 const carpeta=process.env.AFRISAN_CARPETA_RESULTADOS?path.resolve(process.env.AFRISAN_CARPETA_RESULTADOS):directory;await fs.mkdir(carpeta,{recursive:true});
 await fs.writeFile(path.join(carpeta,'resultados_graficos.json'),JSON.stringify(report,null,2));
 await fs.rm(profile,{recursive:true,force:true});await fs.rm(environment.Persistencia__FotosPath,{recursive:true,force:true});
}
