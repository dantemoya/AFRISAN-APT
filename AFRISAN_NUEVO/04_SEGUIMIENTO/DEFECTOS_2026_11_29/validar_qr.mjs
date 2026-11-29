// DEF-07 y DEF-16 (29/11/2026) en el navegador, sobre la API real y PostgreSQL embebido (05 y 07 a 12), sin Supabase.
// - DEF-07: el QR no es obligatorio, pero ayuda a elegir el cilindro en las tres listas: retiro de Bodega (técnico),
//   cambio en terreno (retirado e instalado) y recepción de Bodega. Se aceptan el código corto o con otro formato,
//   la dirección de la ficha y el número de serie; un cilindro que no está en la lista no se elige.
// - DEF-16: «Identificar cilindro» abre la conexión al entrar (Q5), la ficha usa el cilindro ya leído (Q2), pide en
//   paralelo el historial, los pesajes y el QR (Q3) y muestra el tiempo desde la lectura (Q1).
// El lector QR se reemplaza por uno simulado que entrega el texto leído: la cámara física y el tiempo real en el
// celular se prueban con CDP-19 (acción Q7 del plan de mitigación de DEF-16).
// Uso, desde la raíz del repositorio, con la web publicada en .local/web-offline (Validar-Modulos.ps1 la publica):
//   node AFRISAN_NUEVO/04_SEGUIMIENTO/DEFECTOS_2026_11_29/validar_qr.mjs
// AFRISAN_NAVEGADOR: ruta de un navegador Chromium si falta el de Playwright. AFRISAN_CARPETA_RESULTADOS: otra carpeta.
import fs from 'node:fs/promises';
import path from 'node:path';
import http from 'node:http';
import vm from 'node:vm';
import {fileURLToPath,pathToFileURL} from 'node:url';
import {spawn} from 'node:child_process';
import {randomBytes,randomUUID,createHash} from 'node:crypto';
import {deflateSync} from 'node:zlib';

const directory=path.dirname(fileURLToPath(import.meta.url));
const root=path.resolve(directory,'../../..');
const modules=path.join(root,'.local/validacion_sql_contexto/node_modules');
const {PGlite}=await import(pathToFileURL(path.join(modules,'@electric-sql/pglite/dist/index.js')));
const {PGLiteSocketServer}=await import(pathToFileURL(path.join(modules,'@electric-sql/pglite-socket/dist/index.js')));
const {chromium}=await import(pathToFileURL(path.join(modules,'playwright/index.mjs')));
const db=await PGlite.create();
// Varias conexiones: Node corta las que superan el límite y la web hace consultas en paralelo (Q3).
const socket=new PGLiteSocketServer({db,host:'127.0.0.1',port:55432,maxConnections:4});
const dll=process.env.AFRISAN_API_DLL||path.join(root,'AFRISAN_NUEVO/03_CODIGO/Afrisan.Nuevo.Api/bin/Debug/net8.0/Afrisan.Nuevo.Api.dll');
const web=path.join(root,'.local/web-offline/wwwroot');
const base='http://127.0.0.1:5199/api/v1/';
const checks=[];
const report={fecha_utc:new Date().toISOString(),tipo:'API .NET 8 + PostgreSQL embebido + web publicada en el navegador: DEF-07 y DEF-16',comprobaciones:checks};
const profile=path.join(root,'.local/perfil-pruebas-'+randomUUID());await fs.mkdir(profile,{recursive:true});
const environment={...process.env,APPDATA:profile,LOCALAPPDATA:profile,Logging__EventLog__LogLevel__Default:'None',ASPNETCORE_ENVIRONMENT:'Development',ASPNETCORE_URLS:'http://127.0.0.1:5199',
 ConnectionStrings__AfrisanRuntime:'Host=127.0.0.1;Port=55432;Database=postgres;Username=afrisan_api;Password=prueba-local;SSL Mode=Disable;Pooling=false',
 Persistencia__Modo:'PostgreSQL',Persistencia__PruebasLocales:'true',Persistencia__JwtKey:randomBytes(64).toString('base64'),
 Persistencia__FotosPath:path.join(root,'.local/evidencias-prueba-'+randomUUID())};
let processApi,logs='',server,browser;
const delay=ms=>new Promise(r=>setTimeout(r,ms));
function check(ok,name){checks.push({resultado:ok?'OK':'FALLO',comprobacion:name});if(!ok)throw Error(name);console.log('OK:',name);}
function child(args=[]){const p=spawn('dotnet',[dll,...args],{cwd:root,env:environment,windowsHide:true,stdio:['pipe','pipe','pipe']});p.stdout.on('data',x=>logs+=x);p.stderr.on('data',x=>logs+=x);return p;}
async function start(){processApi=child();for(let i=0;i<150;i++){if(processApi.exitCode!==null)throw Error('API no inició: '+logs.slice(-4000));try{if((await fetch('http://127.0.0.1:5199/health/ready')).ok)return;}catch{}await delay(100);}throw Error('API sin respuesta');}
async function stop(){if(processApi&&processApi.exitCode===null){const exited=new Promise(r=>processApi.once('exit',r));processApi.kill();await exited;}processApi=null;}
async function api(route,token,body,method=body===undefined?'GET':'POST'){
 const r=await fetch(base+route,{method,headers:{...(token?{Authorization:'Bearer '+token}:{}),...(body===undefined?{}:{'Content-Type':'application/json'})},body:body===undefined?undefined:JSON.stringify(body)});
 const text=await r.text();if(!r.ok)throw Error(`${method} ${route}: ${r.status} ${text}`);return text?JSON.parse(text):null;
}
function png(color){const crc=b=>{let n=0xffffffff;for(const x of b){n^=x;for(let i=0;i<8;i++)n=n&1?(n>>>1)^0xedb88320:n>>>1;}return(n^0xffffffff)>>>0;};const chunk=(name,data)=>{const b=Buffer.concat([Buffer.from(name),data]);const out=Buffer.alloc(data.length+12);out.writeUInt32BE(data.length);b.copy(out,4);out.writeUInt32BE(crc(b),out.length-4);return out;};const ihdr=Buffer.alloc(13);ihdr.writeUInt32BE(1);ihdr.writeUInt32BE(1,4);ihdr[8]=8;ihdr[9]=2;return Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',ihdr),chunk('IDAT',deflateSync(Buffer.from([0,color,20,30]))),chunk('IEND',Buffer.alloc(0))]).toString('base64');}
const foto=color=>({id:randomUUID(),nombre:`pesaje-${color}.png`,contentType:'image/png',base64:png(color)});
const password='Solo-Pruebas-2026-'+randomUUID();
const login=async email=>(await api('sesiones',null,{email,password}));
const manana=new Intl.DateTimeFormat('en-CA',{timeZone:'America/Santiago'}).format(Date.now()+86400000);
// Lector QR simulado: «Escanear» queda esperando hasta que la prueba entrega el texto leído con __leerQr.
const lectorSimulado=`let pendiente=null;
globalThis.__qrEsperando=()=>pendiente!==null;
globalThis.__leerQr=texto=>{if(!pendiente)return false;performance.clearMarks('afrisan-qr-leido');performance.mark('afrisan-qr-leido');const p=pendiente;pendiente=null;p(texto);return true;};
export async function startCamera(){return new Promise(r=>{pendiente=r;});}
export function stopCamera(){if(pendiente){const p=pendiente;pendiente=null;p(null);}}
export async function readFile(){throw new Error('Lector simulado: usa la cámara.');}
export function downloadQr(){}
export function tiempoDesdeLectura(){const m=performance.getEntriesByName('afrisan-qr-leido','mark').at(-1);performance.clearMarks('afrisan-qr-leido');if(!m)return null;const ms=performance.now()-m.startTime;return ms<=30000?ms:null;}`;

try{
 await fs.access(path.join(web,'index.html')).catch(()=>{throw Error('Falta la web publicada en .local/web-offline: ejecuta Validar-Modulos.ps1 o dotnet publish.');});
 for(const s of ['05_Crear_Afrisan_Sin_Emisiones','07_Habilitar_Persistencia','08_Rectificacion_Pesajes','09_Mantenedores_Bajas','10_Costos_Limites','11_Devolucion_Anulacion_Recarga','12_Codigos_Fotos_Pedido'])
  await db.exec(await fs.readFile(path.join(root,`AFRISAN_NUEVO/02_BASE_DATOS/${s}.sql`),'utf8'));
 await db.exec("ALTER ROLE afrisan_api LOGIN PASSWORD 'prueba-local'");await db.exec('SET ROLE afrisan_api');await socket.start();
 const boot=child(['--crear-administrador']);boot.stdin.end('Prueba\nAdministrador\nadmin@example.invalid\n'+password+'\n'+password+'\n');
 if(await new Promise(r=>boot.once('exit',r))!==0)throw Error('Bootstrap falló: '+logs.slice(-4000));
 await start();
 const admin=(await login('admin@example.invalid')).token;
 for(const rol of ['Bodega','Autorizador','Tecnico'])await api('usuarios',admin,{nombre:'Prueba',apellido:rol,correo:rol.toLowerCase()+'@example.invalid',rol,password});
 const sesiones={Bodega:await login('bodega@example.invalid'),Autorizador:await login('autorizador@example.invalid'),Tecnico:await login('tecnico@example.invalid')};
 const [bodega,autorizador,tecnico]=[sesiones.Bodega.token,sesiones.Autorizador.token,sesiones.Tecnico.token];
 const cliente=await api('clientes',admin,{rut:'76000002-7',nombre:'Cliente QR (prueba)'});
 const sucursal=await api('sucursales',admin,{clienteId:cliente.id,nombre:'Sucursal QR',direccion:'Dirección de prueba'});
 const gas=await api('refrigerantes',bodega,{codigo:'GAS-QR',nombre:'Gas de prueba'});
 const alta=(ubicacion,peso,color,extra={})=>api('cilindros',bodega,{ubicacionInicial:ubicacion,sucursalId:ubicacion==='Sucursal'?sucursal.id:null,refrigeranteId:gas.id,capacidadGr:10000,taraGr:1000,pesoInicialGr:peso,foto:foto(color),...extra});
 const enSucursal=await alta('Sucursal',2500,1),salida=await alta('Bodega',6000,2),libre=await alta('Bodega',6000,3,{numeroSerie:'SER-QR-29'});
 const ot=await api('ordenes-trabajo',autorizador,{idOperacion:randomUUID(),sucursalId:sucursal.id,sucursal:sucursal.nombre,direccion:sucursal.direccion,descripcion:'Prueba del QR en terreno',
  tecnicoEmail:'tecnico@example.invalid',detalle:[{refrigeranteId:gas.id,grSolicitados:10000,grAutorizados:10000}],cilindrosARetirar:[enSucursal.codigo],solicitante:'Jefe de local (prueba)',prioridad:'Normal',fechaProgramada:manana});
 await api(`ordenes-trabajo/${ot.id}/entregas`,tecnico,{idOperacion:randomUUID(),codigo:salida.codigo,pesoBrutoGr:5900,foto:foto(10)});
 const entorno=await api('entorno');
 check(true,`Datos: OT ${ot.codigo}, retirado previsto ${enSucursal.codigo}, despachado ${salida.codigo} y disponible ${libre.codigo} (serie SER-QR-29)`);

 // Web publicada, con la dirección de esta API, como en validar_local.mjs.
 const config=JSON.stringify({ApiBaseUrl:base});
 const tipos={'.html':'text/html','.js':'text/javascript','.json':'application/json','.css':'text/css','.wasm':'application/wasm','.woff':'font/woff','.woff2':'font/woff2','.png':'image/png','.svg':'image/svg+xml'};
 server=http.createServer(async(req,res)=>{try{
  const p=decodeURIComponent(new URL(req.url,'http://localhost').pathname);
  if(p==='/appsettings.json'){res.setHeader('Content-Type','application/json');res.end(config);return;}
  if(p==='/service-worker-assets.js'){const st={self:{}};vm.runInNewContext(await fs.readFile(path.join(web,'service-worker-assets.js'),'utf8'),st);const m=st.self.assetsManifest;m.assets=m.assets.filter(x=>x.url!=='appsettings.json');m.assets.push({url:'appsettings.json',hash:'sha256-'+createHash('sha256').update(config).digest('base64')});res.setHeader('Content-Type','text/javascript');res.end('self.assetsManifest = '+JSON.stringify(m));return;}
  let f=path.resolve(web,'.'+p);if(f!==web&&!f.startsWith(web+path.sep)){res.writeHead(403);res.end();return;}
  try{if(!(await fs.stat(f)).isFile())f=path.join(web,'index.html');}catch{f=path.join(web,'index.html');}
  res.setHeader('Content-Type',tipos[path.extname(f)]||'application/octet-stream');res.end(await fs.readFile(f));
 }catch{res.writeHead(500);res.end();}});
 await new Promise(r=>server.listen(5286,'localhost',r));
 browser=await chromium.launch({headless:true,executablePath:process.env.AFRISAN_NAVEGADOR||undefined});
 // Sin service worker: así el lector simulado reemplaza al real y cada consulta pasa por la red.
 const context=await browser.newContext({viewport:{width:1360,height:900},serviceWorkers:'block'});
 await context.route('**/js/qr-reader.js',route=>route.fulfill({status:200,contentType:'text/javascript',body:lectorSimulado}));
 const page=await context.newPage();
 const errores=[];page.on('pageerror',e=>errores.push(e.message));
 const red=[];page.on('request',r=>red.push({url:r.url(),metodo:r.method(),inicio:Date.now(),fin:null}));
 page.on('requestfinished',r=>{const x=red.findLast(q=>q.url===r.url()&&q.fin===null);if(x)x.fin=Date.now();});
 const url='http://localhost:5286';
 await page.goto(url+'/acceso');await page.locator('#correo').waitFor({timeout:60000});
 async function comoRol(rol,ruta){
  const s=sesiones[rol];
  await page.evaluate(({s,e,rol})=>{
   localStorage.setItem('afrisan_nuevo.sesion',JSON.stringify({Token:s.token,Vence:new Date(Date.now()+3600000).toISOString(),Nombre:'Prueba '+rol,Rol:rol,Usuario:rol.toLowerCase()+'@example.invalid'}));
   localStorage.setItem('afrisan_nuevo.instancia',e.instancia);
   localStorage.setItem('afrisan_nuevo.entorno',JSON.stringify({Instancia:e.instancia,Modo:e.modo,PasswordDemo:'',Cuentas:[]}));
  },{s,e:entorno,rol});
  await page.goto(url+ruta);
 }
 // Pulsa «Escanear QR del cilindro» en la sección que contiene el selector y entrega el texto leído.
 async function escanear(selector,texto){
  await page.locator('section',{has:page.locator(selector)}).getByRole('button',{name:'Escanear QR del cilindro',exact:true}).click();
  await page.waitForFunction(()=>globalThis.__qrEsperando?.());
  await page.evaluate(t=>globalThis.__leerQr(t),texto);
 }
 const valor=selector=>page.locator(selector).inputValue();
 const variante=codigo=>codigo.replace(/^AF-0*/,'af-'); // «AF-00003» leído como «af-3»

 // DEF-07 · Retiro de Bodega (técnico): por número de serie, resuelto por la API.
 await comoRol('Tecnico',`/ordenes/${ot.id}`);
 await page.locator(`#entrega-codigo option[value="${libre.codigo}"]`).waitFor({state:'attached',timeout:60000});
 await escanear('#entrega-codigo','SER-QR-29');
 await page.getByText(`Cilindro ${libre.codigo} elegido por su QR.`).waitFor();
 check(await valor('#entrega-codigo')===libre.codigo,`Retiro de Bodega: el QR con el número de serie elige ${libre.codigo} en la lista`);
 await escanear('#entrega-codigo','AF-99999');
 await page.getByRole('alert').filter({hasText:'no está en la lista de esta pantalla'}).waitFor();
 check(await valor('#entrega-codigo')===libre.codigo,'Un QR de un cilindro que no está en la lista no cambia la elección y lo informa');

 // DEF-07 · Cambio en terreno: retirado con otro formato del código e instalado con la dirección de su ficha.
 await page.goto(`${url}/ordenes/${ot.id}/operacion/${randomUUID()}`);
 await page.locator('#op-retirado').waitFor({timeout:60000});
 await escanear('#op-retirado',variante(enSucursal.codigo));
 await page.getByText(`Cilindro ${enSucursal.codigo} elegido por su QR.`).waitFor();
 check(await valor('#op-retirado')===enSucursal.codigo,`Terreno: el QR leído como «${variante(enSucursal.codigo)}» elige el retirado ${enSucursal.codigo}`);
 await escanear('#op-instalado',`https://afrisan.azurewebsites.net/cilindros/${salida.codigo}`);
 await page.getByText(`Cilindro ${salida.codigo} elegido por su QR.`).waitFor();
 check(await valor('#op-instalado')===salida.codigo,`Terreno: el QR con la dirección de la ficha elige el instalado ${salida.codigo}`);
 await page.getByText('Guardado en este dispositivo a las').waitFor();
 check(true,'Elegir por QR guarda el borrador local igual que elegir de la lista');
 check(await page.locator('#op-retirado').isEnabled()&&await page.locator('#op-instalado').isEnabled(),'La lista sigue disponible: el QR no es obligatorio');

 // DEF-07 · Recepción de Bodega: el despachado que no se usó se elige por su QR.
 await comoRol('Bodega',`/ordenes/${ot.id}`);
 await page.locator(`#recepcion-codigo option[value="${salida.codigo}"]`).waitFor({state:'attached',timeout:60000});
 await escanear('#recepcion-codigo',salida.codigo.toLowerCase());
 await page.getByText(`Cilindro ${salida.codigo} elegido por su QR.`).waitFor();
 check(await valor('#recepcion-codigo')===salida.codigo,`Recepción de Bodega: el QR elige ${salida.codigo}`);

 // DEF-16 · Identificar → ficha.
 red.length=0;
 await page.goto(url+'/identificar');
 await page.getByRole('button',{name:'Usar cámara',exact:true}).waitFor({timeout:60000});
 await delay(500);
 check(red.some(r=>r.metodo==='GET'&&r.url===base+'entorno'),'Q5: al abrir «Identificar cilindro» se consulta /entorno para dejar abierta la conexión');
 await page.getByRole('button',{name:'Usar cámara',exact:true}).click();
 await page.waitForFunction(()=>globalThis.__qrEsperando?.());
 const desde=red.length;
 await page.evaluate(t=>globalThis.__leerQr(t),libre.codigo);
 await page.waitForURL(`**/cilindros/${libre.codigo}`);
 await page.getByRole('heading',{name:libre.codigo,exact:true}).waitFor();
 await page.getByText('desde la lectura del QR').waitFor();
 await page.locator('.qr-panel img').waitFor();
 const tras=red.slice(desde).filter(r=>r.metodo==='GET'&&r.url.startsWith(base+'cilindros/'));
 const ficha=tras.filter(r=>r.url===base+'cilindros/'+libre.codigo);
 check(ficha.length===1,`Q2: el cilindro se consulta una vez al leer el QR y la ficha no lo vuelve a pedir (consultas: ${ficha.length})`);
 const partes=['historial','pesajes','qr'].map(s=>tras.find(r=>r.url===`${base}cilindros/${libre.codigo}/${s}`));
 check(partes.every(Boolean),'La ficha pide el historial, los pesajes y el QR');
 check(Math.max(...partes.map(p=>p.inicio))<=Math.min(...partes.map(p=>p.fin??Infinity)),'Q3: las tres consultas de la ficha se hacen en paralelo (todas comienzan antes de que termine la primera)');
 const texto=await page.getByText('desde la lectura del QR').innerText();
 const segundos=Number(texto.match(/en ([0-9]+,[0-9]) s/)?.[1].replace(',','.'));
 check(Number.isFinite(segundos)&&segundos<2,`Q1: la ficha muestra el tiempo desde la lectura (${texto.trim()}); con la API local, bajo 2 s`);
 check(errores.length===0,'Las pantallas funcionan sin errores de JavaScript'+(errores.length?`: ${errores[0]}`:''));
 report.estado='CORRECTO';
}catch(error){report.estado='FALLO';report.error=error.message;console.error(error.message);if(process.env.AFRISAN_LOGS)console.error(logs.slice(-6000));process.exitCode=1;}
finally{
 if(browser)await browser.close();if(server){server.closeAllConnections();await new Promise(r=>server.close(r));}
 await stop();await socket.stop();await db.close();
 report.cantidad_comprobaciones=checks.length;
 const carpeta=process.env.AFRISAN_CARPETA_RESULTADOS?path.resolve(process.env.AFRISAN_CARPETA_RESULTADOS):directory;await fs.mkdir(carpeta,{recursive:true});
 await fs.writeFile(path.join(carpeta,'resultados_qr.json'),JSON.stringify(report,null,2));
 await fs.rm(profile,{recursive:true,force:true});await fs.rm(environment.Persistencia__FotosPath,{recursive:true,force:true});
 console.log('Resultado:',report.estado,'Comprobaciones:',checks.length);
}
