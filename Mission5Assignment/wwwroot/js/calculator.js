/**
 * Cosmere Tutoring Calculator – client-side logic.
 * Uses jQuery to validate the hours input and compute total cost (hours × hourly rate).
 * Only loaded on the Calculator page via the Scripts section in Calculator.cshtml.
 */
$(function () {
    // Hourly rate (must match the value shown in the read-only input on the page)
    var hourlyRate = 25;

    // Cache jQuery references to the form elements
    var $hours = $('#hours');
    var $total = $('#total');
    var $hoursError = $('#hoursError');
    var $calculateBtn = $('#calculateBtn');

    // When the user clicks "Calculate Total", validate and compute
    $calculateBtn.on('click', function () {
        var value = $hours.val().trim();
        $hoursError.hide();

        // Validation: must not be empty
        if (value === '') {
            $hoursError.text('Please enter a number of hours.').show();
            $total.val('');
            return;
        }

        // Validation: must be a valid number
        var num = parseFloat(value);
        if (isNaN(num)) {
            $hoursError.text('Please enter a valid number.').show();
            $total.val('');
            return;
        }

        // Validation: must be positive
        if (num <= 0) {
            $hoursError.text('Please enter a positive number of hours.').show();
            $total.val('');
            return;
        }

        // Compute total and display in currency format
        var result = num * hourlyRate;
        $total.val('$' + result.toFixed(2));
    });
});
