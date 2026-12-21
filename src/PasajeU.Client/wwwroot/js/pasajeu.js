window.pasajeu = {
  leer: function (clave) {
    try { return localStorage.getItem(clave); } catch { return null; }
  },
  guardar: function (clave, valor) {
    try { localStorage.setItem(clave, valor); } catch { }
  },
  borrar: function (clave) {
    try { localStorage.removeItem(clave); } catch { }
  }
};

window.escanerPasajeU = (function () {
  let lector = null;
  let referencia = null;
  let procesando = false;

  function leido(texto) {
    if (procesando || !referencia) return;
    procesando = true;
    try { if (lector && lector.getState() === 2) lector.pause(true); } catch { }
    referencia.invokeMethodAsync('QrLeido', texto);
  }

  return {
    iniciar: async function (ref, elementoId) {
      referencia = ref;
      procesando = false;
      if (!lector) lector = new Html5Qrcode(elementoId, { verbose: false });
      const config = { fps: 10, qrbox: function (w, h) { const lado = Math.floor(Math.min(w, h) * 0.75); return { width: lado, height: lado }; } };
      try {
        await lector.start({ facingMode: 'environment' }, config, leido, function () { });
        return '';
      } catch (e) {
        return (e && e.message) ? e.message : String(e);
      }
    },
    reanudar: function () {
      procesando = false;
      try { if (lector && lector.getState() === 3) lector.resume(); } catch { }
    },
    detener: async function () {
      procesando = false;
      try { if (lector && lector.isScanning) await lector.stop(); } catch { }
    },
    escanearArchivo: async function (ref, elementoId, inputId) {
      referencia = ref;
      const input = document.getElementById(inputId);
      if (!input || !input.files || input.files.length === 0) return '';
      if (!lector) lector = new Html5Qrcode(elementoId, { verbose: false });
      try {
        if (lector.isScanning) await lector.stop();
        const texto = await lector.scanFile(input.files[0], false);
        input.value = '';
        procesando = false;
        leido(texto);
        return '';
      } catch (e) {
        input.value = '';
        return 'No se encontró un código QR en la imagen';
      }
    }
  };
})();
