function updateTotal(elementId, data) {
    const total = data.reduce((a, b) => Number(a) + Number(b), 0);
    document.getElementById(elementId).textContent = `Total: ${total}`;
};

function pieChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/AppStatusChartReport",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            var aData = response;
            if (aData.response.length > 0) {

                var aLabels = aData.response[0];
                var aDatasets1 = aData.response[1];
                const total = aDatasets1.reduce((a, b) => a + b, 0);
                document.getElementById('appStatusTotal').textContent = `Total: ${total}`;
                var bgColors = [
                    'rgba(140, 148, 156)',
                    'rgba(255, 159, 64)',
                    'rgba(255, 99, 132)',
                    'rgba(212, 223, 26)',
                    'rgba(75, 192, 192)',
                    'rgba(225, 241, 104)',
                    'rgba(153, 102, 255)',
                    'rgba(243, 180, 237)',
                    'rgba(84, 247, 174)'

                ];
                var borderColor = [
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff'
                ]

                var ctx1 = document.getElementById("applicatioStatusDougnutChart").getContext('2d');

                if (myDougnutChart) {
                    myDougnutChart.destroy();
                }

                myDougnutChart = new Chart(ctx1, {
                    type: 'doughnut',
                    responsive: false,
                    data: response,
                    data: {
                        labels: aLabels,
                        datasets: [{
                            label: '',
                            data: aDatasets1,
                            backgroundColor: bgColors,
                            borderColor: borderColor
                        }]
                    },
                    options: {
                        cutout: 100,
                        layout: {
                            padding: 60
                        },
                        plugins: {
                            labels: {
                                render: 'label',
                                fontColor: '#000',
                                position: 'outside'
                            },
                            legend: {
                                display: false
                            },
                            datalabels: {
                                color: '#000',
                                font: {
                                    size: 10,
                                },
                                anchor: 'end',
                                align: 'end',
                                offset: 10,
                                formatter: (value, context) => {
                                    const label = context.chart.data.labels[context.dataIndex];
                                    return `${label}: ${value}`;
                                },
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            }
                        }
                    },
                    plugins: [ChartDataLabels]
                });
            }
            else {

                const canvas = document.getElementById('applicatioStatusDougnutChart');
                const ctx = canvas.getContext('2d');

                if (myDougnutChart) {
                    myDougnutChart.destroy();
                }
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });
    followUpPieChart(fromDate, toDate);
}

function followUpPieChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/FollowUpChartReport",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: fromDate },
        contentType: "application/json",
        success: function (response) {
            debugger;
            var aData = response;
            if (aData.response.length > 0) {
                var aLabels = ['FollowUp1', 'FollowUp2', 'FollowUp3'];
                var aDatasets1 = aData.response[0];
                const followUpTotal = aDatasets1.reduce((a, b) => Number(a) + Number(b), 0);
                document.getElementById('followUpTotal').textContent = `Total: ${followUpTotal}`;
                var bgColors = [
                    'rgba(140, 148, 156)',
                    'rgba(255, 159, 64)',
                    'rgba(255, 99, 132)',
                ];
                var borderColor = [
                    '#fff',
                    '#fff',
                    '#fff',
                ]
                var ctx1 = document.getElementById("followUpPieChart").getContext('2d');

                if (myPieChart) {
                    myPieChart.destroy();
                }
                myPieChart = new Chart(ctx1, {
                    type: 'pie',
                    responsive: false,
                    data: response,
                    data: {
                        labels: aLabels,
                        datasets: [{
                            label: '',
                            data: aDatasets1,
                            backgroundColor: bgColors,
                            borderColor: borderColor
                        }]
                    },
                    options: {
                        layout: {
                            padding: 60
                        },
                        plugins: {
                            id: 'noDataPlugin',
                            afterDraw: (chart) => {
                                const data = chart.data.datasets[0].data;
                                const allZero = data.every(val => Number(val) === 0);

                                if (!data || data.length === 0 || allZero) {
                                    const ctx = chart.ctx;
                                    ctx.save();
                                    ctx.textAlign = 'center';
                                    ctx.textBaseline = 'middle';
                                    ctx.font = '16px Arial';
                                    ctx.fillStyle = 'black';
                                    ctx.fillText('No Record Found', chart.width / 2, chart.height / 2);
                                    ctx.restore();
                                }
                            },
                            legend: {
                                display: false
                            },
                            datalabels: {
                                color: '#000',
                                font: {
                                    size: 10,
                                },
                                anchor: 'end',
                                align: 'end',
                                offset: 10,
                                formatter: (value, context) => {
                                    const label = context.chart.data.labels[context.dataIndex];
                                    return `${label}: ${value}`;
                                },
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            }
                        }
                    },
                    plugins: [ChartDataLabels]
                });
            }
            else {
                $('#followUpPieChart').distroy();
                const canvas = document.getElementById('followUpPieChart');
                const ctx = canvas.getContext('2d');

                if (myPieChart) {
                    myPieChart.destroy();
                }

                ctx.clearRect(0, 0, canvas.width, canvas.height);

                ctx.save();
                ctx.textAlign = 'center';
                ctx.textBaseline = 'middle';
                ctx.font = '16px Arial';
                ctx.fillStyle = 'gray';
                ctx.fillText('No Record Found', canvas.width / 2, canvas.height / 2);
                ctx.restore();
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });

    TATStatusChart(fromDate, toDate);
}

function TATStatusChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/TATBasedChart",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            var aData = response;
            if (aData.response.length > 0) {
                var aLabels = aData.response[0];
                var aDatasets1 = aData.response[1];
                const TATStatusTotal = aDatasets1.reduce((a, b) => a + b, 0);
                document.getElementById('TATStatusTotal').textContent = `Total: ${TATStatusTotal}`;
                var bgColors = [
                    '#ff0202',
                    '#ff00dc',
                    '#f26f21',
                    '#318902',
                ];
                var borderColor = [
                    '#fff',
                    '#fff',
                    '#fff',
                    '#fff',
                ]
                var ctx1 = document.getElementById("TATStatusDougnutChart").getContext('2d');

                if (TATChart) {
                    TATChart.destroy();
                }
                TATChart = new Chart(ctx1, {
                    type: 'pie',
                    responsive: false,
                    data: response,
                    data: {
                        labels: aLabels,
                        datasets: [{
                            label: '',
                            data: aDatasets1,
                            backgroundColor: bgColors,
                            borderColor: borderColor
                        }]
                    },
                    options: {
                        layout: {
                            padding: 60
                        },
                        plugins: {
                            legend: {
                                display: false
                            },
                            datalabels: {
                                color: '#000',
                                font: {
                                    size: 10,
                                },
                                anchor: 'end',
                                align: 'end',
                                offset: 10,
                                formatter: (value, context) => {
                                    const label = context.chart.data.labels[context.dataIndex];
                                    return `${label}: ${value}`;
                                },
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            }
                        }
                    },
                    plugins: [ChartDataLabels]
                });
            }
            else {
                const canvas = document.getElementById('TATStatusDougnutChart');
                const ctx = canvas.getContext('2d');

                if (TATChart) {
                    TATChart.destroy();
                }

                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });
    auditorDougnutChart(fromDate, toDate);
}

function auditorDougnutChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/GetAuditorChart",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            ;
            var aData = response;
            if (aData.response.length > 0) {
                //var aLabels = aData.response[0];
                var aLabels = ['Completed', 'Pending'];
                var auditorData = aData.response[0];
                updateTotal('auditorTotal', auditorData);
                var bgColors = [
                    'rgba(140, 148, 156)',
                    'rgba(255, 159, 64)',
                ];
                var borderColor = [
                    '#fff',
                    '#fff',
                ]
                var ctx1 = document.getElementById("auditorDougnutChart").getContext('2d');

                if (auditorChart) {
                    auditorChart.destroy();
                }
                auditorChart = new Chart(ctx1, {
                    type: 'doughnut',
                    responsive: false,
                    data: response,
                    data: {
                        labels: aLabels,
                        datasets: [{
                            label: '',
                            data: auditorData,
                            backgroundColor: bgColors,
                            borderColor: borderColor
                        }]
                    },
                    options: {
                        cutout: 100,
                        layout: {
                            padding: 60
                        },
                        plugins: {
                            legend: {
                                display: false
                            },
                            datalabels: {
                                color: '#000',
                                font: {
                                    size: 10,
                                },
                                anchor: 'end',
                                align: 'end',
                                offset: 10,
                                formatter: (value, context) => {
                                    const label = context.chart.data.labels[context.dataIndex];
                                    return `${label}: ${value}`;
                                },
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            }
                        }
                    },
                    plugins: [ChartDataLabels]
                });
            }
            else {
                const canvas = document.getElementById('auditorDougnutChart');
                const ctx = canvas.getContext('2d');

                if (auditorChart) {
                    auditorChart.destroy();
                }

                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }


    });

    psvStatusChart(fromDate, toDate);
}

function psvStatusChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/PsvStatusChartReport",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            ;
            var aData = response;
            if (aData.response.length > 0) {
                var aPsvStatus = aData.response[0];
                var aLabels = aData.response[1];
                var aDatasets1 = aData.response[2];
                var aDatasets2 = aData.response[3];
                var aDatasets3 = aData.response[4];
                var aDatasets4 = aData.response[5];
                var combinedTotal = aDatasets1.map((v, i) =>
                    Number(v) + Number(aDatasets2[i]) + Number(aDatasets3[i]) + Number(aDatasets4[i])
                );
                //updateTotal('psvTotal', combinedTotal);
                const data1 = {
                    labels: aPsvStatus,
                    /*color: '#fff',*/
                    datasets: [
                        {
                            label: 'Verified',
                            data: aDatasets1,
                            backgroundColor: 'rgba(140, 148, 156)',
                            borderColor: '#fff',
                            borderWidth: 1,
                            barThickness: 20

                        },
                        {
                            label: 'Pending',
                            data: aDatasets2,
                            backgroundColor: 'rgba(255, 159, 64)',
                            borderColor: '#fff',
                            borderWidth: 1,
                            barThickness: 20
                        },
                        {
                            label: 'Red Flag',
                            data: aDatasets3,
                            backgroundColor: 'rgba(255, 99, 132)',
                            borderColor: '#fff',
                            borderWidth: 1,
                            barThickness: 20
                        },
                        {
                            label: 'Followup with Provider',
                            data: aDatasets4,
                            backgroundColor: 'rgba(84, 247, 174)',
                            borderColor: '#fff',
                            borderWidth: 1,
                            barThickness: 20
                        }
                    ]
                };

                var ctx1 = document.getElementById("PSVStatusStackChart").getContext('2d');
                if (myStackChart) {
                    myStackChart.destroy();
                }
                myStackChart = new Chart(ctx1, {
                    type: 'bar',
                    data: data1,
                    options: {
                        responsive: true,
                        scales: {
                            x: {
                                stacked: true,
                                title: {
                                    display: true,
                                    text: 'PSV Check',
                                    color: '#f26f21'
                                },
                                grid: { display: false },
                                ticks: { color: 'black' },
                                border: { color: 'black' }
                            },
                            y: {
                                stacked: true,
                                title: {
                                    display: true,
                                    text: 'Stage Count of PSV Check',
                                    color: '#f26f21'
                                },
                                beginAtZero: true,
                                grid: { display: false },
                                ticks: {
                                    color: 'black',
                                    stepSize: 1,
                                    callback: function (value) {
                                        // Skipping decimal points
                                        return Math.floor(value);
                                    }
                                },
                                border: { color: 'black' }
                            }
                        },
                        plugins: {
                            datalabels: {
                                /*color: "#ffffff",*/
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            },
                            legend: {
                                display: true,
                                data: aLabels
                            }
                        },

                    }, plugins: [ChartDataLabels]
                });

            }
            else {

                const canvas = document.getElementById('PSVStatusStackChart');
                const ctx = canvas.getContext('2d');
                if (myStackChart) {
                    myStackChart.destroy();
                }
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });
    if (window.SessionData?.userRole != 'UserAgent') {
        auditErrorCategoryStatusChart(fromDate, toDate)
    }
}

function auditDougnutChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/GetAuditorChart",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            var aData = response;
            if (aData.response.length > 0) {
                //var aLabels = aData.response[0];
                var aLabels = ['Completed', 'Pending'];
                var auditData = aData.response[0];
                updateTotal('auditTotal', auditData);
                var bgColors = [
                    'rgba(140, 148, 156)',
                    'rgba(255, 159, 64)',
                ];
                var borderColor = [
                    '#fff',
                    '#fff',
                ]
                var ctx1 = document.getElementById("dougnutChart").getContext('2d');

                if (myDougnutChart) {
                    myDougnutChart.destroy();
                }
                myDougnutChart = new Chart(ctx1, {
                    type: 'doughnut',
                    responsive: false,
                    data: response,
                    data: {
                        labels: aLabels,
                        datasets: [{
                            label: '',
                            data: auditData,
                            backgroundColor: bgColors,
                            borderColor: borderColor
                        }]
                    },
                    options: {
                        cutout:73,
                        layout: {
                            padding: 60
                        },
                        plugins: {
                            legend: {
                                display: false
                            },
                            datalabels: {
                                color: '#000',
                                font: {
                                    size: 10,
                                },
                                anchor: 'end',
                                align: 'end',
                                offset: 10,
                                formatter: (value, context) => {
                                    const label = context.chart.data.labels[context.dataIndex];
                                    return `${label}: ${value}`;
                                }
                            }
                        }
                    },
                    plugins: [ChartDataLabels]
                });
            }
            else {
                const canvas = document.getElementById('dougnutChart');
                const ctx = canvas.getContext('2d');

                if (myDougnutChart) {
                    myDougnutChart.destroy();
                }

                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }


    });

    auditErrorCategoryStatusChart(fromDate, toDate)

}

function auditErrorCategoryStatusChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/GetAuditorErrorCategoryChart",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            var aData = response;
            if (aData.response.length > 0) {
                var aLabels = aData.response[0];
                var aDatasets1 = aData.response[1];
                const total = aDatasets1.reduce((a, b) => a + b, 0);
                document.getElementById('errorCategoryTotal').textContent = `Total: ${total}`;
                const data1 = {
                    labels: aLabels,
                    datasets: [
                        {
                            data: aDatasets1,
                            backgroundColor: '#005071',
                            borderColor: '#fff',
                            borderWidth: 1
                        }
                    ]
                };

                var ctx1 = document.getElementById("auditErroCategoryBarChart").getContext('2d');
                if (errorCategoryBarChart) {
                    errorCategoryBarChart.destroy();
                }
                errorCategoryBarChart = new Chart(ctx1, {
                    type: 'bar',
                    data: data1,
                    options: {
                        indexAxis: 'y',
                        responsive: true,
                        scales: {
                            x: {
                                stacked: false,
                                title: {
                                    display: true,
                                    text: 'PSV Check',
                                    color: '#f26f21'
                                },
                                grid: { display: false },
                                ticks: {
                                    color: 'black',
                                    stepSize: 1,
                                },
                                border: { color: 'black' }
                            },
                            y: {
                                stacked: false,
                                title: {
                                    display: true,
                                    text: 'Error Count',
                                    color: '#f26f21'
                                },
                                beginAtZero: true,
                                grid: { display: false },
                                ticks: { color: 'black' },
                                border: { color: 'black' }
                            }
                        },
                        plugins: {
                            datalabels: {
                                color: "#ffffff",
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            },
                            legend: {
                                display: false,
                                data: aLabels
                            }
                        },

                    }, plugins: [ChartDataLabels]
                });

            }
            else {

                const canvas = document.getElementById('auditErroCategoryBarChart');
                const ctx = canvas.getContext('2d');
                if (errorCategoryBarChart) {
                    errorCategoryBarChart.destroy();
                }
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });
    auditErrorPercentageStatusChart(fromDate, toDate)
}

function auditErrorPercentageStatusChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/GetAuditorErrorPecentageChart",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            var aData = response;
            if (aData.response.length > 0) {
                var aLabels = aData.response[0];
                var aDatasets1 = aData.response[1];
                const data1 = {
                    labels: aLabels,
                    datasets: [
                        {
                            data: aDatasets1,
                            backgroundColor: '#005071',
                            borderColor: '#fff',
                            borderWidth: 1,
                            barThickness: 45
                        }
                    ]
                };

                var ctx1 = document.getElementById("auditErroPercentageBarChart").getContext('2d');
                if (erroPerBarChart) {
                    erroPerBarChart.destroy();
                }
                erroPerBarChart = new Chart(ctx1, {
                    type: 'bar',
                    data: data1,
                    options: {

                        responsive: true,
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Weeks in Month',
                                    color: '#f26f21'
                                },
                                grid: { display: false },
                                ticks: {
                                    color: 'black',

                                },
                                border: { color: 'black' }
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Error % (Percentage)',
                                    color: '#f26f21'
                                },
                                beginAtZero: true,
                                grid: { display: false },
                                ticks: {
                                    color: 'black',
                                    max: 100
                                },
                                border: { color: 'black' }
                            }
                        },
                        plugins: {
                            datalabels: {
                                color: "#ffffff",
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            },
                            legend: {
                                display: false,
                                data: aLabels,
                                labels: {
                                    color: '#fff'
                                }
                            }
                        },

                    }, plugins: [ChartDataLabels]
                });

            }
            else {

                const canvas = document.getElementById('auditErroPercentageBarChart');
                const ctx = canvas.getContext('2d');
                if (erroPerBarChart) {
                    erroPerBarChart.destroy();
                }
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });
    auditErrorCountStatusChart(fromDate, toDate);
}

function auditErrorCountStatusChart(fromDate, toDate) {
    $.ajax({
        url: "/Provider/GetAuditorErrorCountChart",
        type: 'GET',
        data: { FromDate: fromDate, ToDate: toDate },
        contentType: "application/json",
        success: function (response) {
            var aData = response;
            if (aData.response.length > 0) {
                var aLabels = aData.response[0];
                var aDatasets1 = aData.response[1];
                const total = aDatasets1.reduce((a, b) => a + b, 0);
                document.getElementById('errorCountTotal').textContent = `Total: ${total}`;
                const data1 = {
                    labels: aLabels,
                    datasets: [
                        {
                            data: aDatasets1,
                            backgroundColor: '#005071',
                            borderColor: '#ffffff',
                            borderWidth: 1,

                        }
                    ]
                };

                var ctx1 = document.getElementById("auditErroCountBarChart").getContext('2d');
                if (errrCountBarChart) {
                    errrCountBarChart.destroy();
                }
                errrCountBarChart = new Chart(ctx1, {
                    type: 'bar',
                    data: data1,
                    options: {
                        responsive: true,
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Date',
                                    color: '#f26f21'
                                },
                                grid: { display: false },
                                ticks: { color: 'black' },
                                border: { color: 'black' }
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Error Count',
                                    color: '#f26f21'
                                },
                                beginAtZero: true,
                                grid: { display: false },
                                ticks: {
                                    color: 'black',
                                    stepSize: 1,
                                },
                                border: { color: 'black' }
                            }
                        },
                        plugins: {
                            datalabels: {
                                color: "#ffffff",
                                display: function (context) {
                                    var index = context.dataIndex;
                                    var value = context.dataset.data[index];
                                    return value > 0; // display labels with a value greater than 0
                                }
                            },
                            legend: {
                                display: false,
                                data: aLabels
                            }
                        },

                    }, plugins: [ChartDataLabels]
                });

            }
            else {

                const canvas = document.getElementById('auditErroCountBarChart');
                const ctx = canvas.getContext('2d');
                if (errrCountBarChart) {
                    errrCountBarChart.destroy();
                }
                ctx.clearRect(0, 0, canvas.width, canvas.height);
            }
        },
        error: function (xhr, status, error) {
            $('#responseMsg').text('Error: ' + error);
        }
    });

}
