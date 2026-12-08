package pl.papnachi.csharpexercises.unitconverter;

import android.app.Activity;
import android.os.Bundle;
import android.view.Gravity;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.text.InputType;
import android.widget.LinearLayout;
import android.widget.ScrollView;
import android.widget.Spinner;
import android.widget.AdapterView;
import android.widget.TextView;
import android.widget.Toast;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.util.Locale;

public final class MainActivity extends Activity {
	private static final String[] CATEGORIES = {"Temperatura", "Długość", "Masa"};
	private static final String[][] UNITS = {
		{"°C", "°F", "K"},
		{"m", "km", "cm", "mile"},
		{"kg", "g", "lb"}
	};

	private EditText valueInput;
	private Spinner categorySpinner;
	private Spinner fromSpinner;
	private Spinner toSpinner;
	private TextView result;

	@Override
	protected void onCreate(Bundle state) {
		super.onCreate(state);
		getWindow().setStatusBarColor(0xFF1565C0);
		getWindow().setNavigationBarColor(0xFF1565C0);
		setContentView(createLayout());
	}

	private View createLayout() {
		ScrollView scroll = new ScrollView(this);
		scroll.setFillViewport(true);
		LinearLayout root = new LinearLayout(this);
		root.setOrientation(LinearLayout.VERTICAL);
		root.setPadding(dp(20), dp(24), dp(20), dp(20));
		root.setFitsSystemWindows(true);
		scroll.addView(root);

		TextView heading = new TextView(this);
		heading.setText("Przelicznik jednostek");
		heading.setTextSize(24);
		root.addView(heading, withBottomMargin(-1, dp(20)));

		categorySpinner = spinner(CATEGORIES);
		addLabel(root, "Rodzaj jednostki");
		root.addView(categorySpinner, withBottomMargin(-1, dp(12)));

		valueInput = new EditText(this);
		valueInput.setSingleLine(true);
		valueInput.setInputType(InputType.TYPE_CLASS_NUMBER | InputType.TYPE_NUMBER_FLAG_DECIMAL | InputType.TYPE_NUMBER_FLAG_SIGNED);
		valueInput.setHint("Wpisz wartość");
		addLabel(root, "Wartość");
		root.addView(valueInput, withBottomMargin(-1, dp(12)));

		fromSpinner = spinner(UNITS[0]);
		addLabel(root, "Z jednostki");
		root.addView(fromSpinner, withBottomMargin(-1, dp(12)));

		toSpinner = spinner(UNITS[0]);
		addLabel(root, "Na jednostkę");
		root.addView(toSpinner, withBottomMargin(-1, dp(16)));

		Button convert = new Button(this);
		convert.setText("Przelicz");
		convert.setOnClickListener(v -> convert());
		root.addView(convert, withBottomMargin(-1, dp(14)));

		result = new TextView(this);
		result.setTextSize(20);
		result.setGravity(Gravity.CENTER);
		result.setPadding(dp(8), dp(12), dp(8), dp(12));
		root.addView(result, new LinearLayout.LayoutParams(-1, -2));
		categorySpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
			@Override
			public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
				updateUnits(position);
			}

			@Override
			public void onNothingSelected(AdapterView<?> parent) {
			}
		});
		return scroll;
	}

	private Spinner spinner(String[] values) {
		Spinner spinner = new Spinner(this);
		spinner.setAdapter(createAdapter(values));
		return spinner;
	}

	private ArrayAdapter<String> createAdapter(String[] values) {
		ArrayAdapter<String> adapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, values);
		adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
		return adapter;
	}

	private void updateUnits(int category) {
		String[] units = UNITS[category];
		fromSpinner.setAdapter(createAdapter(units));
		toSpinner.setAdapter(createAdapter(units));
		toSpinner.setSelection(units.length > 1 ? 1 : 0);
		result.setText("");
	}

	private void convert() {
		String raw = valueInput.getText().toString().trim().replace(',', '.');
		final double value;
		try {
			value = Double.parseDouble(raw);
		} catch (NumberFormatException exception) {
			valueInput.setError("Wpisz poprawną liczbę");
			return;
		}
		if (!Double.isFinite(value)) {
			valueInput.setError("Wpisz skończoną liczbę");
			return;
		}
		valueInput.setError(null);

		int category = categorySpinner.getSelectedItemPosition();
		int from = fromSpinner.getSelectedItemPosition();
		int to = toSpinner.getSelectedItemPosition();
		double base = toBase(value, category, from);
		if (category == 0 && base < -273.15) {
			Toast.makeText(this, "Temperatura nie może być niższa od zera bezwzględnego.", Toast.LENGTH_LONG).show();
			return;
		}
		double converted = fromBase(base, category, to);
		DecimalFormatSymbols symbols = DecimalFormatSymbols.getInstance(Locale.getDefault());
		String formatted = new DecimalFormat("0.####", symbols).format(converted);
		result.setText("Wynik: " + formatted + " " + UNITS[category][to]);
	}

	private double toBase(double value, int category, int unit) {
		if (category == 0) {
			if (unit == 1) return (value - 32) * 5 / 9;
			if (unit == 2) return value - 273.15;
			return value;
		}
		if (category == 1) {
			double[] factors = {1, 1000, 0.01, 1609.344};
			return value * factors[unit];
		}
		double[] factors = {1, 0.001, 0.45359237};
		return value * factors[unit];
	}

	private double fromBase(double value, int category, int unit) {
		if (category == 0) {
			if (unit == 1) return value * 9 / 5 + 32;
			if (unit == 2) return value + 273.15;
			return value;
		}
		if (category == 1) {
			double[] factors = {1, 1000, 0.01, 1609.344};
			return value / factors[unit];
		}
		double[] factors = {1, 0.001, 0.45359237};
		return value / factors[unit];
	}

	private void addLabel(LinearLayout parent, String text) {
		TextView label = new TextView(this);
		label.setText(text);
		label.setTextSize(15);
		parent.addView(label, withBottomMargin(-1, dp(4)));
	}

	private LinearLayout.LayoutParams withBottomMargin(int width, int height) {
		LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(width, height);
		params.bottomMargin = dp(8);
		return params;
	}

	private int dp(int value) {
		return Math.round(value * getResources().getDisplayMetrics().density);
	}
}
