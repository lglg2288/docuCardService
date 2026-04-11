var generateBtn = document.getElementById('generateBtn');
const slider = document.getElementById('category');
const display = document.getElementById('selectedCategoryValue');

const categoryValues = ['тяжкое', 'небольшой тяжести', 'средней тяжести', 'особо тяжкое'];
slider.addEventListener('input', function () {
    const index = parseInt(this.value - 1);
    display.textContent = categoryValues[index];
});

const directionSlider = document.getElementById('direction');
const directionDisplay = document.getElementById('selectedDirectionValue');
const directionLabels = ['Общеуголовная', 'Коррупционная', 'Экономическая', 'Налоговая', 'Коррупционно-экономическая'];
const directionCodes = ['01', '10', '02', '03', '12'];
directionSlider.addEventListener('input', function () {
    directionDisplay.textContent = directionLabels[parseInt(this.value)];
});
directionDisplay.textContent = directionLabels[0];

document.addEventListener('DOMContentLoaded', function () {
    var dateInput = document.getElementById('applicationDate');
    var dateInput1 = document.getElementById('dateCrime');
    var dateInput2 = document.getElementById('dateInit');
    if (dateInput) {
        var today = new Date();
        dateInput.value = today.toISOString().split('T')[0];
        dateInput1.value = today.toISOString().split('T')[0];
        dateInput2.value = today.toISOString().split('T')[0];
    }



    //var today = new Date();
    //var year = today.getFullYear();
    //var month = String(today.getMonth() + 1).padStart(2, '0');
    //var day = String(today.getDate()).padStart(2, '0');
    //var formattedDate = year + '-' + month + '-' + day;

    //dateInput.value = formattedDate;
});

generateBtn.addEventListener('click', async () => {
    const requestData = {
        Year: document.getElementById('year').value,
        CriminalCaseNumber: document.getElementById('registrationNumber').value,
        MessageRegistrationNumber: document.getElementById('messageRegistrationNumber').value,
        MessageRegistrationDate: document.getElementById('applicationDate').value,
        DateCrime: document.getElementById('dateCrime').value,
        DateInit: document.getElementById('dateInit').value,
        Article: document.getElementById('article').value,
        Part: document.getElementById('part').value,
        Point: document.getElementById('point').value,
        Category: document.getElementById('category').value,
        Direction: directionCodes[parseInt(document.getElementById('direction').value)],
        DamageTotal: document.getElementById('damageTotal').value || null,
        CrimeLocation: document.getElementById('crimeLocation').value || null,
        CrimeLocationOkato: document.getElementById('crimeLocationOkato').value || null,
        AdditionalCharacteristics: document.getElementById('additionalCharacteristics').value || null,
        DetectionService: document.getElementById('detectionService').value || null,
        VictimSocialStatus: document.getElementById('victimSocialStatus').value || null,
        VictimOfficialPosition: document.getElementById('victimOfficialPosition').value || null,
        CriminalSocialStatus: document.getElementById('criminalSocialStatus').value || null,
        CriminalOfficialPosition: document.getElementById('criminalOfficialPosition').value || null,
        CrimeMethod: document.getElementById('crimeMethod').value || null,
        CrimeMotive: document.getElementById('crimeMotive').value || null,
    };
    if (!requestData.CriminalCaseNumber) return alert("Введите номер уголовного дела");
    try {
        const response = await fetch('/api/docu/generate', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'  // <-- обязательно!
            },
            body: JSON.stringify(requestData)  // объект → JSON строка
        });

        if (!response.ok) {
            const text = await response.text();
            throw new Error('Ошибка: ' + response.status + ' — ' + text);
        }

        // Получаем zip и даём скачать
        const blob = await response.blob();
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'documents.zip';
        a.click(); 
    }
    catch (error) {
        console.error(error);
        alert(error.message);
    }
});