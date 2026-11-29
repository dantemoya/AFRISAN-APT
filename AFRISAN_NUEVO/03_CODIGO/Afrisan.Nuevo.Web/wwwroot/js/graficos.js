// Gráficos propios de AFRISAN (D-51). Blazor dibuja cada serie en SVG con medidas en píxeles: este archivo
// le informa el ancho real del gráfico y le pasa las flechas del teclado para recorrer las columnas sin
// desplazar la página. No cambia estilos: la CSP de la web no admite estilos en línea.
window.afrisanGraficos = {
    observar(contenedor, referencia) {
        const llamar = (metodo, valor) => referencia.invokeMethodAsync(metodo, valor).catch(() => { });
        let ultimo = 0;
        const observador = new ResizeObserver(() => {
            const ancho = Math.round(contenedor.clientWidth);
            if (ancho > 0 && ancho !== ultimo) { ultimo = ancho; llamar('Redimensionar', ancho); }
        });
        observador.observe(contenedor);
        const teclas = ['ArrowLeft', 'ArrowRight', 'Home', 'End'];
        const alPulsar = evento => {
            if (!teclas.includes(evento.key) || !evento.target.closest('svg.graf-svg')) return;
            evento.preventDefault();
            llamar('Tecla', evento.key);
        };
        contenedor.addEventListener('keydown', alPulsar);
        return {
            soltar() {
                observador.disconnect();
                contenedor.removeEventListener('keydown', alPulsar);
            }
        };
    }
};
