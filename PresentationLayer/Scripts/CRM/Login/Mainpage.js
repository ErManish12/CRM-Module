$(document).ready(function () {
    getAgentPerfStats().done(showStatsAndCharts);

    $("#agentPerfStats").tabs();

    $("#toggleButton").on('click', ToggleSidebar);

    $("#SearchField1").on("change", ShowHide);

    $('#inline-datepicker').datepicker({

        enableOnReadonly: true,
        todayHighlight: true,
    });

    $("#inline-datepicker").on("change", ShowCallbacks);
    $("#callbacksCalendar").on("change", ShowCallbacks);
    setCalendarDateAndShowCallbacks();

    ShowUpcomingCallbacks();

    // hide the Upcoming Callbacks sections on page load
    //slideClose();

    $('#ui-id-6').click(function () {
        $('.tabpanel').hide();
        $('#tabs-6').show();
        $('.tablink').removeClass('active');
        $('#ui-id-6').addClass('active');
    });

    $('#ui-id-1').click(function () {
        $('.tabpanel').hide();
        $('#tabs-1').show();
        $('.tablink').removeClass('active');
        $('#ui-id-1').addClass('active');
    });

    $('#ui-id-2').click(function () {
        $('.tabpanel').hide();
        $('#tabs-2').show();
        $('.tablink').removeClass('active');
        $('#ui-id-2').addClass('active');
    });

    $('#ui-id-3').click(function () {
        $('.tabpanel').hide();
        $('#tabs-3').show();
        $('.tablink').removeClass('active');
        $('#ui-id-3').addClass('active');
    });

    $('#ui-id-4').click(function () {
        $('.tabpanel').hide();
        $('#tabs-4').show();
        $('.tablink').removeClass('active');
        $('#ui-id-4').addClass('active');
    });

    $('#ui-id-5').click(function () {
        $('.tabpanel').hide();
        $('#tabs-5').show();
        $('.tablink').removeClass('active');
        $('#ui-id-5').addClass('active');
    });

    // make the Overall tab as default one that shows up when the landing page opens
    $('#ui-id-6').click();
});

function getAgentPerfStats() {
    //var dashStats;
    return $.ajax({
        url: "/Login/GetAgentPerfStats",
        type: "GET",
        dataType: 'json'//,
    //    success: function (response, textStatus, jqXHR) {
    //        dashStats = $.parseJSON(response.data);
    //    },
    //    error: function () {
    //        //alert("An error occurred !");
    //    },
    //    complete: function () {
    //        isDataFetchComplete = true;
    //    }
    });

    //return dashStats;
}

function showStatsAndCharts(response) {
    var agentStats = $.parseJSON(response.data);
    $("#statsTotalSubmission_Overall").html(agentStats.TotalCalls);
    $("#statsCallHandled_Overall").html(agentStats.TotalSalesCalls);
    var convRatio = parseFloat(agentStats.ConversionRatio).toFixed(2);
    $("#statsConversionRate_Overall").html(convRatio);

    var model_YTD = {
        TotalCalls: agentStats.TotalCalls_YTD, TotalSalesCalls: agentStats.TotalSalesCalls_YTD, ConversionRatio: agentStats.ConversionRatio_YTD,
        MA: agentStats.MA_YTD, MS: agentStats.MS_YTD, PDP: agentStats.PDP_YTD, ANC: agentStats.ANC_YTD
    }
    $("#statsTotalSubmission_YTD").html(model_YTD.TotalCalls);
    $("#statsCallHandled_YTD").html(model_YTD.TotalSalesCalls);
    convRatio = parseFloat(model_YTD.ConversionRatio).toFixed(2);
    $("#statsConversionRate_YTD").html(convRatio);
    intializeYTDcharts(model_YTD);

    var model_MTD = {
        TotalCalls: agentStats.TotalCalls_MTD, TotalSalesCalls: agentStats.TotalSalesCalls_MTD, ConversionRatio: agentStats.ConversionRatio_MTD,
        MA: agentStats.MA_MTD, MS: agentStats.MS_MTD, PDP: agentStats.PDP_MTD, ANC: agentStats.ANC_MTD
    }
    $("#statsTotalSubmission_MTD").html(model_MTD.TotalCalls);
    $("#statsCallHandled_MTD").html(model_MTD.TotalSalesCalls);
    convRatio = parseFloat(model_MTD.ConversionRatio).toFixed(2);
    $("#statsConversionRate_MTD").html(convRatio);
    intializeMTDcharts(model_MTD);

    var model_Last7days = {
        TotalCalls: agentStats.TotalCalls_Last7days, TotalSalesCalls: agentStats.TotalSalesCalls_Last7days, ConversionRatio: agentStats.ConversionRatio_Last7days,
        MA: agentStats.MA_Last7days, MS: agentStats.MS_Last7days, PDP: agentStats.PDP_Last7days, ANC: agentStats.ANC_Last7days
    }
    $("#statsTotalSubmission_Last7days").html(model_Last7days.TotalCalls);
    $("#statsCallHandled_Last7days").html(model_Last7days.TotalSalesCalls);
    convRatio = parseFloat(model_Last7days.ConversionRatio).toFixed(2);
    $("#statsConversionRate_Last7days").html(convRatio);
    intialize7dayscharts(model_Last7days);

    var model_Last3days = {
        TotalCalls: agentStats.TotalCalls_Last3days, TotalSalesCalls: agentStats.TotalSalesCalls_Last3days, ConversionRatio: agentStats.ConversionRatio_Last3days,
        MA: agentStats.MA_Last3days, MS: agentStats.MS_Last3days, PDP: agentStats.PDP_Last3days, ANC: agentStats.ANC_Last3days
    }
    $("#statsTotalSubmission_Last3days").html(model_Last3days.TotalCalls);
    $("#statsCallHandled_Last3days").html(model_Last3days.TotalSalesCalls);
    convRatio = parseFloat(model_Last3days.ConversionRatio).toFixed(2);
    $("#statsConversionRate_Last3days").html(convRatio);
    intialize3dayscharts(model_Last3days);

    var model_Today = {
        TotalCalls: agentStats.TotalCalls_Today, TotalSalesCalls: agentStats.TotalSalesCalls_Today, ConversionRatio: agentStats.ConversionRatio_Today,
        MA: agentStats.MA_Today, MS: agentStats.MS_Today, PDP: agentStats.PDP_Today, ANC: agentStats.ANC_Today
    }
    $("#statsTotalSubmission_Today").html(model_Today.TotalCalls);
    $("#statsCallHandled_Today").html(model_Today.TotalSalesCalls);
    convRatio = parseFloat(model_Today.ConversionRatio).toFixed(2);
    $("#statsConversionRate_Today").html(convRatio);
    intializeTodaycharts(model_Today);
}

function intializeYTDcharts(model) {
    if ($("#chartContainer_YTD_1").length) {

        var ctx = $("#chartContainer_YTD_1").get(0).getContext("2d")
        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 50);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var gradientStrokeGreen = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeGreen.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStrokeGreen.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegendGreen = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var gradientStroke4 = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStroke4.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStroke4.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegend4 = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var policyChartData = {
            datasets: [{
                data: [model.MA,model.MS, model.PDP, model.ANC],
                backgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                hoverBackgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                borderColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                legendColor: [
                    gradientLegendBlue,
                    gradientLegendGreen,
                    gradientLegendRed,
                    gradientLegend4
                ]
            }],

            // These labels appear in the legend and in the tooltips when hovering different arcs
            labels: [
                'MA',
                'MS',
                'PDP',
                'ANC'
            ]
        };
        var policyChartOptions = {
            responsive: true,
            animation: {
                animateScale: true,
                animateRotate: true
            },
            legend: false,
            legendCallback: function (chart) {
                var text = [];
                text.push('<ul>');
                for (var i = 0; i < policyChartData.datasets[0].data.length; i++) {
                    text.push('<li><span class="legend-dots" style="background:' +
                        policyChartData.datasets[0].legendColor[i] +
                        '"></span>');
                    if (policyChartData.labels[i]) {
                        text.push(policyChartData.labels[i]);
                    }
                    text.push('<span class="float-right">' + policyChartData.datasets[0].data[i] + "%" + '</span>')
                    text.push('</li>');
                }
                text.push('</ul>');
                return text.join('');
            }
        };
        var policyChartCanvas = $("#chartContainer_YTD_1").get(0).getContext("2d");
        var policyChart = new Chart(policyChartCanvas, {
            type: 'doughnut',
            data: policyChartData,
            options: policyChartOptions
        });
        $("#legend_YTD_1").html(policyChart.generateLegend());
    }

    if ($("#chartContainer_YTD_2").length) {
        Chart.defaults.global.legend.labels.usePointStyle = true;
        var ctx = document.getElementById('chartContainer_YTD_2').getContext("2d");

        var gradientStrokeViolet = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeViolet.addColorStop(0, 'rgba(218, 140, 255, 1)');
        gradientStrokeViolet.addColorStop(1, 'rgba(154, 85, 255, 1)');
        var gradientLegendViolet = 'linear-gradient(to right, rgba(218, 140, 255, 1), rgba(154, 85, 255, 1))';

        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 360);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var myChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Lapse','Cross Sell'],
                datasets: [
                    {
                        labels: ['Lapse', 'Cross Sell'],
                        data: [30,10],
                        borderColor: [gradientStrokeBlue, gradientStrokeRed],
                        backgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        hoverBackgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        legendColor: [gradientLegendBlue, gradientLegendRed],
                        pointRadius: 0,
                        fill: false,
                        borderWidth: 1,
                        fill: 'origin',
                        categoryPercentage: 0.5,
                        barPercentage: 0.5
                        
                    }
                ]
            },
            options: {
                responsive: true,
                legend: false,
                legendCallback: function (chart) {
                    var text = [];
                    text.push('<ul>');
                    for (var i = 0; i < chart.data.labels.length; i++) {
                        text.push('<li><span class="legend-dots" style="background:' +
                            chart.data.datasets[0].legendColor[i] +
                            '"></span>');
                        if (chart.data.labels[i]) {
                            text.push(chart.data.labels[i]);
                        }
                        text.push('</li>');
                    }
                    text.push('</ul>');
                    return text.join('');
                },
                scales: {
                    yAxes: [{
                        scaleLabel: {
                            display: true,
                            labelString: 'Policy Count'
                        },
                        ticks: {
                            display: true,
                            min: 0,
                            stepSize: 10,
                            max: 40
                        },
                        gridLines: {
                            drawBorder: false,
                            color: '#322f2f',
                            zeroLineColor: '#322f2f'
                        }
                    }],
                    xAxes: [{
                        gridLines: {
                            display: false,
                            drawBorder: false,
                            color: 'rgba(0,0,0,1)',
                            zeroLineColor: 'rgba(235,237,242,1)'
                        },
                        ticks: {
                            padding: 10,
                            fontColor: "#9c9fa6",
                            autoSkip: true,
                        }
                    }]
                }
            },
            elements: {
                point: {
                    radius: 0
                }
            }
        })
        $("#legend_YTD_2").html(myChart.generateLegend());
    }
}

function intializeMTDcharts(model) {
    if ($("#chartContainer_MTD_1").length) {

        var ctx = $("#chartContainer_MTD_1").get(0).getContext("2d")
        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 50);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var gradientStrokeGreen = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeGreen.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStrokeGreen.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegendGreen = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var gradientStroke4 = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStroke4.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStroke4.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegend4 = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var policyChartData = {
            datasets: [{
                data: [model.MA, model.MS, model.PDP, model.ANC],
                backgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                hoverBackgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                borderColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                legendColor: [
                    gradientLegendBlue,
                    gradientLegendGreen,
                    gradientLegendRed,
                    gradientLegend4
                ]
            }],

            // These labels appear in the legend and in the tooltips when hovering different arcs
            labels: [
                'MA',
                'MS',
                'PDP',
                'ANC'
            ]
        };
        var policyChartOptions = {
            responsive: true,
            animation: {
                animateScale: true,
                animateRotate: true
            },
            legend: false,
            legendCallback: function (chart) {
                var text = [];
                text.push('<ul>');
                for (var i = 0; i < policyChartData.datasets[0].data.length; i++) {
                    text.push('<li><span class="legend-dots" style="background:' +
                        policyChartData.datasets[0].legendColor[i] +
                        '"></span>');
                    if (policyChartData.labels[i]) {
                        text.push(policyChartData.labels[i]);
                    }
                    text.push('<span class="float-right">' + policyChartData.datasets[0].data[i] + "%" + '</span>')
                    text.push('</li>');
                }
                text.push('</ul>');
                return text.join('');
            }
        };
        var policyChartCanvas = $("#chartContainer_MTD_1").get(0).getContext("2d");
        var policyChart = new Chart(policyChartCanvas, {
            type: 'doughnut',
            data: policyChartData,
            options: policyChartOptions
        });
        $("#legend_MTD_1").html(policyChart.generateLegend());
    }

    if ($("#chartContainer_MTD_2").length) {
        Chart.defaults.global.legend.labels.usePointStyle = true;
        var ctx = document.getElementById('chartContainer_MTD_2').getContext("2d");

        var gradientStrokeViolet = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeViolet.addColorStop(0, 'rgba(218, 140, 255, 1)');
        gradientStrokeViolet.addColorStop(1, 'rgba(154, 85, 255, 1)');
        var gradientLegendViolet = 'linear-gradient(to right, rgba(218, 140, 255, 1), rgba(154, 85, 255, 1))';

        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 360);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var myChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Lapse', 'Cross Sell'],
                datasets: [
                    {
                        labels: ['Lapse', 'Cross Sell'],
                        data: [2, 3],
                        borderColor: [gradientStrokeBlue, gradientStrokeRed],
                        backgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        hoverBackgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        legendColor: [gradientLegendBlue, gradientLegendRed],
                        pointRadius: 0,
                        fill: false,
                        borderWidth: 1,
                        fill: 'origin',
                        categoryPercentage: 0.5,
                        barPercentage: 0.5

                    }
                ]
            },
            options: {
                responsive: true,
                legend: false,
                legendCallback: function (chart) {
                    var text = [];
                    text.push('<ul>');
                    for (var i = 0; i < chart.data.labels.length; i++) {
                        text.push('<li><span class="legend-dots" style="background:' +
                            chart.data.datasets[0].legendColor[i] +
                            '"></span>');
                        if (chart.data.labels[i]) {
                            text.push(chart.data.labels[i]);
                        }
                        text.push('</li>');
                    }
                    text.push('</ul>');
                    return text.join('');
                },
                scales: {
                    yAxes: [{
                        scaleLabel: {
                            display: true,
                            labelString: 'Policy Count'
                        },
                        ticks: {
                            display: true,
                            min: 0,
                            stepSize: 10,
                            max: 40
                        },
                        gridLines: {
                            drawBorder: false,
                            color: '#322f2f',
                            zeroLineColor: '#322f2f'
                        }
                    }],
                    xAxes: [{
                        gridLines: {
                            display: false,
                            drawBorder: false,
                            color: 'rgba(0,0,0,1)',
                            zeroLineColor: 'rgba(235,237,242,1)'
                        },
                        ticks: {
                            padding: 10,
                            fontColor: "#9c9fa6",
                            autoSkip: true,
                        }
                    }]
                }
            },
            elements: {
                point: {
                    radius: 0
                }
            }
        })
        $("#legend_MTD_2").html(myChart.generateLegend());
    }
}

function intialize7dayscharts(model) {
    if ($("#chartContainer_Last7days_1").length) {

        var ctx = $("#chartContainer_Last7days_1").get(0).getContext("2d")
        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 50);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var gradientStrokeGreen = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeGreen.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStrokeGreen.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegendGreen = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var gradientStroke4 = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStroke4.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStroke4.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegend4 = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var policyChartData = {
            datasets: [{
                data: [model.MA, model.MS, model.PDP, model.ANC],
                backgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                hoverBackgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                borderColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                legendColor: [
                    gradientLegendBlue,
                    gradientLegendGreen,
                    gradientLegendRed,
                    gradientLegend4
                ]
            }],

            // These labels appear in the legend and in the tooltips when hovering different arcs
            labels: [
                'MA',
                'MS',
                'PDP',
                'ANC'
            ]
        };
        var policyChartOptions = {
            responsive: true,
            animation: {
                animateScale: true,
                animateRotate: true
            },
            legend: false,
            legendCallback: function (chart) {
                var text = [];
                text.push('<ul>');
                for (var i = 0; i < policyChartData.datasets[0].data.length; i++) {
                    text.push('<li><span class="legend-dots" style="background:' +
                        policyChartData.datasets[0].legendColor[i] +
                        '"></span>');
                    if (policyChartData.labels[i]) {
                        text.push(policyChartData.labels[i]);
                    }
                    text.push('<span class="float-right">' + policyChartData.datasets[0].data[i] + "%" + '</span>')
                    text.push('</li>');
                }
                text.push('</ul>');
                return text.join('');
            }
        };
        var policyChartCanvas = $("#chartContainer_Last7days_1").get(0).getContext("2d");
        var policyChart = new Chart(policyChartCanvas, {
            type: 'doughnut',
            data: policyChartData,
            options: policyChartOptions
        });
        $("#legend_Last7days_1").html(policyChart.generateLegend());
    }

    if ($("#chartContainer_Last7days_2").length) {
        Chart.defaults.global.legend.labels.usePointStyle = true;
        var ctx = document.getElementById('chartContainer_Last7days_2').getContext("2d");

        var gradientStrokeViolet = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeViolet.addColorStop(0, 'rgba(218, 140, 255, 1)');
        gradientStrokeViolet.addColorStop(1, 'rgba(154, 85, 255, 1)');
        var gradientLegendViolet = 'linear-gradient(to right, rgba(218, 140, 255, 1), rgba(154, 85, 255, 1))';

        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 360);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var myChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Lapse', 'Cross Sell'],
                datasets: [
                    {
                        labels: ['Lapse', 'Cross Sell'],
                        data: [0,0],
                        borderColor: [gradientStrokeBlue, gradientStrokeRed],
                        backgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        hoverBackgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        legendColor: [gradientLegendBlue, gradientLegendRed],
                        pointRadius: 0,
                        fill: false,
                        borderWidth: 1,
                        fill: 'origin',
                        categoryPercentage: 0.5,
                        barPercentage: 0.5

                    }
                ]
            },
            options: {
                responsive: true,
                legend: false,
                legendCallback: function (chart) {
                    var text = [];
                    text.push('<ul>');
                    for (var i = 0; i < chart.data.labels.length; i++) {
                        text.push('<li><span class="legend-dots" style="background:' +
                            chart.data.datasets[0].legendColor[i] +
                            '"></span>');
                        if (chart.data.labels[i]) {
                            text.push(chart.data.labels[i]);
                        }
                        text.push('</li>');
                    }
                    text.push('</ul>');
                    return text.join('');
                },
                scales: {
                    yAxes: [{
                        scaleLabel: {
                            display: true,
                            labelString: 'Policy Count'
                        },
                        ticks: {
                            display: true,
                            min: 0,
                            stepSize: 10,
                            max: 40
                        },
                        gridLines: {
                            drawBorder: false,
                            color: '#322f2f',
                            zeroLineColor: '#322f2f'
                        }
                    }],
                    xAxes: [{
                        gridLines: {
                            display: false,
                            drawBorder: false,
                            color: 'rgba(0,0,0,1)',
                            zeroLineColor: 'rgba(235,237,242,1)'
                        },
                        ticks: {
                            padding: 10,
                            fontColor: "#9c9fa6",
                            autoSkip: true,
                        }
                    }]
                }
            },
            elements: {
                point: {
                    radius: 0
                }
            }
        })
        $("#legend_Last7days_2").html(myChart.generateLegend());
    }
}

function intialize3dayscharts(model) {
    if ($("#chartContainer_Last3days_1").length) {

        var ctx = $("#chartContainer_Last3days_1").get(0).getContext("2d")
        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 50);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var gradientStrokeGreen = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeGreen.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStrokeGreen.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegendGreen = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var gradientStroke4 = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStroke4.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStroke4.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegend4 = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var policyChartData = {
            datasets: [{
                data: [model.MA, model.MS, model.PDP, model.ANC],
                backgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                hoverBackgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                borderColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                legendColor: [
                    gradientLegendBlue,
                    gradientLegendGreen,
                    gradientLegendRed,
                    gradientLegend4
                ]
            }],

            // These labels appear in the legend and in the tooltips when hovering different arcs
            labels: [
                'MA',
                'MS',
                'PDP',
                'ANC'
            ]
        };
        var policyChartOptions = {
            responsive: true,
            animation: {
                animateScale: true,
                animateRotate: true
            },
            legend: false,
            legendCallback: function (chart) {
                var text = [];
                text.push('<ul>');
                for (var i = 0; i < policyChartData.datasets[0].data.length; i++) {
                    text.push('<li><span class="legend-dots" style="background:' +
                        policyChartData.datasets[0].legendColor[i] +
                        '"></span>');
                    if (policyChartData.labels[i]) {
                        text.push(policyChartData.labels[i]);
                    }
                    text.push('<span class="float-right">' + policyChartData.datasets[0].data[i] + "%" + '</span>')
                    text.push('</li>');
                }
                text.push('</ul>');
                return text.join('');
            }
        };
        var policyChartCanvas = $("#chartContainer_Last3days_1").get(0).getContext("2d");
        var policyChart = new Chart(policyChartCanvas, {
            type: 'doughnut',
            data: policyChartData,
            options: policyChartOptions
        });
        $("#legend_Last3days_1").html(policyChart.generateLegend());
    }

    if ($("#chartContainer_Last3days_2").length) {
        Chart.defaults.global.legend.labels.usePointStyle = true;
        var ctx = document.getElementById('chartContainer_Last3days_2').getContext("2d");

        var gradientStrokeViolet = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeViolet.addColorStop(0, 'rgba(218, 140, 255, 1)');
        gradientStrokeViolet.addColorStop(1, 'rgba(154, 85, 255, 1)');
        var gradientLegendViolet = 'linear-gradient(to right, rgba(218, 140, 255, 1), rgba(154, 85, 255, 1))';

        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 360);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var myChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Lapse', 'Cross Sell'],
                datasets: [
                    {
                        labels: ['Lapse', 'Cross Sell'],
                        data: [0, 1],
                        borderColor: [gradientStrokeBlue, gradientStrokeRed],
                        backgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        hoverBackgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        legendColor: [gradientLegendBlue, gradientLegendRed],
                        pointRadius: 0,
                        fill: false,
                        borderWidth: 1,
                        fill: 'origin',
                        categoryPercentage: 0.5,
                        barPercentage: 0.5

                    }
                ]
            },
            options: {
                responsive: true,
                legend: false,
                legendCallback: function (chart) {
                    var text = [];
                    text.push('<ul>');
                    for (var i = 0; i < chart.data.labels.length; i++) {
                        text.push('<li><span class="legend-dots" style="background:' +
                            chart.data.datasets[0].legendColor[i] +
                            '"></span>');
                        if (chart.data.labels[i]) {
                            text.push(chart.data.labels[i]);
                        }
                        text.push('</li>');
                    }
                    text.push('</ul>');
                    return text.join('');
                },
                scales: {
                    yAxes: [{
                        scaleLabel: {
                            display: true,
                            labelString: 'Policy Count'
                        },
                        ticks: {
                            display: true,
                            min: 0,
                            stepSize: 10,
                            max: 40
                        },
                        gridLines: {
                            drawBorder: false,
                            color: '#322f2f',
                            zeroLineColor: '#322f2f'
                        }
                    }],
                    xAxes: [{
                        gridLines: {
                            display: false,
                            drawBorder: false,
                            color: 'rgba(0,0,0,1)',
                            zeroLineColor: 'rgba(235,237,242,1)'
                        },
                        ticks: {
                            padding: 10,
                            fontColor: "#9c9fa6",
                            autoSkip: true,
                        }
                    }]
                }
            },
            elements: {
                point: {
                    radius: 0
                }
            }
        })
        $("#legend_Last3days_2").html(myChart.generateLegend());
    }
}

function intializeTodaycharts(model) {
    if ($("#chartContainer_Today_1").length) {

        var ctx = $("#chartContainer_Today_1").get(0).getContext("2d")
        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 50);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var gradientStrokeGreen = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeGreen.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStrokeGreen.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegendGreen = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var gradientStroke4 = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStroke4.addColorStop(0, 'rgba(6, 185, 157, 1)');
        gradientStroke4.addColorStop(1, 'rgba(132, 217, 210, 1)');
        var gradientLegend4 = 'linear-gradient(to right, rgba(6, 185, 157, 1), rgba(132, 217, 210, 1))';

        var policyChartData = {
            datasets: [{
                data: [model.MA, model.MS, model.PDP, model.ANC],
                backgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                hoverBackgroundColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                borderColor: [
                    gradientStrokeBlue,
                    gradientStrokeGreen,
                    gradientStrokeRed,
                    gradientStroke4
                ],
                legendColor: [
                    gradientLegendBlue,
                    gradientLegendGreen,
                    gradientLegendRed,
                    gradientLegend4
                ]
            }],

            // These labels appear in the legend and in the tooltips when hovering different arcs
            labels: [
                'MA',
                'MS',
                'PDP',
                'ANC'
            ]
        };
        var policyChartOptions = {
            responsive: true,
            animation: {
                animateScale: true,
                animateRotate: true
            },
            legend: false,
            legendCallback: function (chart) {
                var text = [];
                text.push('<ul>');
                for (var i = 0; i < policyChartData.datasets[0].data.length; i++) {
                    text.push('<li><span class="legend-dots" style="background:' +
                        policyChartData.datasets[0].legendColor[i] +
                        '"></span>');
                    if (policyChartData.labels[i]) {
                        text.push(policyChartData.labels[i]);
                    }
                    text.push('<span class="float-right">' + policyChartData.datasets[0].data[i] + "%" + '</span>')
                    text.push('</li>');
                }
                text.push('</ul>');
                return text.join('');
            }
        };
        var policyChartCanvas = $("#chartContainer_Today_1").get(0).getContext("2d");
        var policyChart = new Chart(policyChartCanvas, {
            type: 'doughnut',
            data: policyChartData,
            options: policyChartOptions
        });
        $("#legend_Today_1").html(policyChart.generateLegend());
    }

    if ($("#chartContainer_Today_2").length) {
        Chart.defaults.global.legend.labels.usePointStyle = true;
        var ctx = document.getElementById('chartContainer_Today_2').getContext("2d");

        var gradientStrokeViolet = ctx.createLinearGradient(0, 0, 0, 181);
        gradientStrokeViolet.addColorStop(0, 'rgba(218, 140, 255, 1)');
        gradientStrokeViolet.addColorStop(1, 'rgba(154, 85, 255, 1)');
        var gradientLegendViolet = 'linear-gradient(to right, rgba(218, 140, 255, 1), rgba(154, 85, 255, 1))';

        var gradientStrokeBlue = ctx.createLinearGradient(0, 0, 0, 360);
        gradientStrokeBlue.addColorStop(0, 'rgba(54, 215, 232, 1)');
        gradientStrokeBlue.addColorStop(1, 'rgba(177, 148, 250, 1)');
        var gradientLegendBlue = 'linear-gradient(to right, rgba(54, 215, 232, 1), rgba(177, 148, 250, 1))';

        var gradientStrokeRed = ctx.createLinearGradient(0, 0, 0, 300);
        gradientStrokeRed.addColorStop(0, 'rgba(255, 191, 150, 1)');
        gradientStrokeRed.addColorStop(1, 'rgba(254, 112, 150, 1)');
        var gradientLegendRed = 'linear-gradient(to right, rgba(255, 191, 150, 1), rgba(254, 112, 150, 1))';

        var myChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Lapse', 'Cross Sell'],
                datasets: [
                    {
                        labels: ['Lapse', 'Cross Sell'],
                        data: [0, 0],
                        borderColor: [gradientStrokeBlue, gradientStrokeRed],
                        backgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        hoverBackgroundColor: [gradientStrokeBlue, gradientStrokeRed],
                        legendColor: [gradientLegendBlue, gradientLegendRed],
                        pointRadius: 0,
                        fill: false,
                        borderWidth: 1,
                        fill: 'origin',
                        categoryPercentage: 0.5,
                        barPercentage: 0.5

                    }
                ]
            },
            options: {
                responsive: true,
                legend: false,
                legendCallback: function (chart) {
                    var text = [];
                    text.push('<ul>');
                    for (var i = 0; i < chart.data.labels.length; i++) {
                        text.push('<li><span class="legend-dots" style="background:' +
                            chart.data.datasets[0].legendColor[i] +
                            '"></span>');
                        if (chart.data.labels[i]) {
                            text.push(chart.data.labels[i]);
                        }
                        text.push('</li>');
                    }
                    text.push('</ul>');
                    return text.join('');
                },
                scales: {
                    yAxes: [{
                        scaleLabel: {
                            display: true,
                            labelString: 'Policy Count'
                        },
                        ticks: {
                            display: true,
                            min: 0,
                            stepSize: 10,
                            max: 40
                        },
                        gridLines: {
                            drawBorder: false,
                            color: '#322f2f',
                            zeroLineColor: '#322f2f'
                        }
                    }],
                    xAxes: [{
                        gridLines: {
                            display: false,
                            drawBorder: false,
                            color: 'rgba(0,0,0,1)',
                            zeroLineColor: 'rgba(235,237,242,1)'
                        },
                        ticks: {
                            padding: 10,
                            fontColor: "#9c9fa6",
                            autoSkip: true,
                        }
                    }]
                }
            },
            elements: {
                point: {
                    radius: 0
                }
            }
        })
        $("#legend_Today_2").html(myChart.generateLegend());
    }
}

function redirectToCallback() {
    var route = "/ScheduledCallbacks/Search?sentFromLanding=true&module=Manage%20Callback(s)";
    window.location.href = route;
}

function redirectToCallbackWithDate() {
    var dateStored = $("#selectedDate").val();
    if (dateStored === '' || dateStored === null) {
        var d = new Date();
        dateStored = d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate();
    }
    //var storedInDate = new Date(dateStored);
    var selectedDate = dateStored; //'2023-04-11';
    var route = "/ScheduledCallbacks/Search?sentFromLanding=true&fromDate=" + selectedDate + "&toDate=" + selectedDate;
    window.location.href = route;
}

function ShowHide() {
    var ddlMY = document.getElementById('SearchField1');

    //alert(ddlMY.value);
    if (ddlMY.value == 'MTD') {
        //
        $("#dvMTD").show();
        $("#dvMTD1").show();
        $("#dvYTD").hide();
        $("#dvYTD1").hide();
    }
    else if (ddlMY.value == 'YTD') {
        //
        $("#dvMTD").hide();
        $("#dvMTD1").hide();
        $("#dvYTD").show();
        $("#dvYTD1").show();
    }
}

function ToggleSidebar() {
    if ($(window).width() > 500) { //your chosen mobile res
        $('.text').toggle(300);
    } else {
        $('.menu').animate({
            width: 'toggle'
        }, 350);
    }
}

function setCalendarDateAndShowCallbacks() {
    var todayDate = new Date();
    $("#inline-datepicker").val(todayDate);
    $("#inline-datepicker").trigger("change");
}

function ShowCallbacks() {
    if ($("#inline-datepicker").val() !== "") {
        var callbackDate = getDateValue($("#inline-datepicker").val());
        var selectedCallbackDate = new Date(callbackDate);
        var selectedDate = selectedCallbackDate.getFullYear() + "-" + (selectedCallbackDate.getMonth() + 1) + "-" + selectedCallbackDate.getDate();
        $("#selectedDate").val(selectedDate);
        $("#CallbacksForSelectedDate").empty();
        $.ajax({
            url: "/Login/FetchCallbacksForSelectedDate",
            type: "GET",
            data: { 'selectedDate': selectedDate },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                result = $.parseJSON(response.data);
                {
                        
                    var callbackDataSection = "";
                    callbackDataSection = "<h5>Callbacks on " + selectedDate + "</h5>";
                    if (result.length > 0) {
                        $.each(result, function (i, data) {
                            var callbackElement = "";
                            //var callbackDateAndTime = data.Callback_DateString;
                            //var callbackDateTime = callbackDateAndTime.replace(" ", " at ");
                            callbackElement =
                                "<p>" +
                                "<img src=\"/Content/Images/Remainder1.jpg\" title=\"F\" alt=\"text5\" style=\"height:20px; width:25px\" />&nbsp;" +
                                "<a href='/ScheduledCallbacks/Search?sentFromLanding=true&callbackId=" + data.ScheduledCallback_ID + "'>Call " +
                                data.CustomerLastName + "," + data.CustomerFirstName + " at " + data.Callback_Time + "hrs</a>" +
                                "</p >";
                            callbackDataSection += callbackElement;
                        })
                    }
                    else {
                        callbackDataSection += "<p>No callbacks scheduled</p>";
                    }
                    $("#CallbacksForSelectedDate").append(callbackDataSection);
                }
            },
            error: function () {
                ;
                //alert("An error occurred !");
            }
        });
    }
}

function ShowUpcomingCallbacks() {
    $("#Upcoming5Callbacks").empty();
    $.ajax({
        url: "/Login/FetchUpcoming5Callbacks",
        type: "GET",
        //data: { 'selectedDate': selectedDate },
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
            {
                var callbackDataSection = "";
                //callbackDataSection = "<h6>Top 5 upcoming callbacks</h6>";
                if (result.length > 0) {
                    $.each(result, function (i, data) {
                        var callbackElement = "";
                        var callbackDateAndTime = data.Callback_DateString;
                        var callbackDateTime = callbackDateAndTime.replace(" ", " at ");
                        callbackElement =
                            "<p>" +
                            "<img src=\"/Content/Images/Remainder1.jpg\" title=\"F\" alt=\"text5\" style=\"height:20px; width:25px\" />&nbsp;" +
                            "<a href='/ScheduledCallbacks/Search?sentFromLanding=true&callbackId=" + data.ScheduledCallback_ID + "'>Call " +
                            data.CustomerLastName + "," + data.CustomerFirstName + " on " + callbackDateTime + "hrs</a>" +
                            "</p >";
                        callbackDataSection += callbackElement;
                    })
                }
                else {
                    callbackDataSection += "<p>No callbacks scheduled</p>";
                }
                $("#Upcoming5Callbacks").append(callbackDataSection);
            }
        },
        error: function () {
            //alert("An error occurred !");
        }
    });
}

function slideOpen() {
    $("#Upcoming5Callbacks").slideDown();
}

function slideClose() {
    $("#Upcoming5Callbacks").slideUp();
}

function getDateValue(val) {
    var retVal = null;
    if (val !== null && val !== "") {
        var dateVal = new Date(val);
        var twoDigitMonth = dateVal.getMonth() + 1;
        twoDigitMonth = twoDigitMonth < 10 ? "0" + twoDigitMonth : twoDigitMonth;
        var twoDigitDate = dateVal.getDate();
        twoDigitDate = twoDigitDate < 10 ? "0" + twoDigitDate : twoDigitDate;
        retVal = dateVal.getFullYear() + "-" + twoDigitMonth + "-" + twoDigitDate;
    }
    else {
        retVal = "";
    }
    return retVal;
}
