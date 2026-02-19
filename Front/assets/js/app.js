document.addEventListener('DOMContentLoaded', function () {
  const form = document.getElementById('boletoForm');
  const btn = document.getElementById('generateBtn');
  const resultDiv = document.getElementById('result');
  const barcodeText = document.getElementById('barcodeText');
  const boletoImage = document.getElementById('boletoImage');
  const feedback = document.getElementById('feedback');
  const validateWrap = document.getElementById('validateWrap');
  const validateBtn = document.getElementById('validateBtn');
  const validateMessage = document.getElementById('validateMessage');

  form.addEventListener('submit', async function (e) {
    e.preventDefault();
    feedback.innerHTML = '';
    barcodeText.textContent = '';
    boletoImage.src = '';
    resultDiv.classList.add('d-none');
    btn.disabled = true;
    btn.textContent = 'Gerando...';

    const date = document.getElementById('dataVencimento').value;
    const valorInput = document.getElementById('valor').value;

    if (!date || !valorInput) {
      feedback.innerHTML = '<div class="alert alert-danger">Preencha a data e o valor.</div>';
      btn.disabled = false;
      btn.textContent = 'Gerar Boleto';
      return;
    }

    const valorNumber = parseFloat(valorInput);
    const payload = { valor: isNaN(valorNumber) ? valorInput : valorNumber, dataVencimento: date };

    try {
      const res = await fetch('http://localhost:7047/api/barcode-generate', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
      });

      if (!res.ok) {
        const txt = await res.text();
        throw new Error(txt || 'Erro na requisição');
      }

      const data = await res.json();

      if (data.barcode) {
        barcodeText.textContent = data.barcode;
        if (validateWrap) validateWrap.classList.remove('d-none');
      }

      if (data.imagemBase64) {
        let b64 = data.imagemBase64;
        if (!/^data:/.test(b64)) b64 = 'data:image/png;base64,' + b64;
        boletoImage.src = b64;
      }

      resultDiv.classList.remove('d-none');
    } catch (err) {
      feedback.innerHTML = `<div class="alert alert-danger">Erro: ${err.message}</div>`;
    } finally {
      btn.disabled = false;
      btn.textContent = 'Gerar Boleto';
    }
  });

  if (validateBtn) {
    validateBtn.addEventListener('click', async function () {
      validateMessage.textContent = '';
      validateBtn.disabled = true;
      validateBtn.textContent = 'Validando...';

      const barcodeValue = barcodeText.textContent || '';
      try {
        const res = await fetch('http://localhost:7106/api/barcode-validate', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ barcode: barcodeValue })
        });

        if (!res.ok) {
          const txt = await res.text();
          throw new Error(txt || 'Erro na validação');
        }

        const data = await res.json();

        // Reset classes
        barcodeText.classList.remove('alert-secondary', 'alert-success', 'alert-danger');
        validateMessage.classList.remove('text-success', 'text-danger');

        if (data && data.valido === true) {
          barcodeText.classList.add('alert-success');
          validateMessage.classList.add('text-success');
          validateMessage.textContent = data.mensagem || 'Boleto válido';
        } else {
          barcodeText.classList.add('alert-danger');
          validateMessage.classList.add('text-danger');
          validateMessage.textContent = (data && data.mensagem) ? data.mensagem : 'Boleto inválido';
        }
      } catch (err) {
        feedback.innerHTML = `<div class="alert alert-danger">Erro: ${err.message}</div>`;
      } finally {
        validateBtn.disabled = false;
        validateBtn.textContent = 'Validar Boleto Gerado';
      }
    });
  }
});
