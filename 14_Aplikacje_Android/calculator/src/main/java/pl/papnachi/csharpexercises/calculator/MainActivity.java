package pl.papnachi.csharpexercises.calculator;

import android.app.Activity;
import android.os.Bundle;
import android.graphics.Typeface;
import android.view.Gravity;
import android.view.View;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.util.Locale;

public final class MainActivity extends Activity {
	private TextView display;
	private double storedValue;
	private String pendingOperation;
	private boolean startNewNumber = true;

	@Override
	protected void onCreate(Bundle state) {
		super.onCreate(state);
		getWindow().setStatusBarColor(0xFF263238);
		getWindow().setNavigationBarColor(0xFF263238);
		setContentView(createLayout());
	}

	private View createLayout() {
		LinearLayout root = new LinearLayout(this);
		root.setOrientation(LinearLayout.VERTICAL);
		root.setPadding(dp(12), dp(12), dp(12), dp(12));
		root.setFitsSystemWindows(true);

		display = new TextView(this);
		display.setText("0");
		display.setTextSize(36);
		display.setTypeface(Typeface.DEFAULT, Typeface.BOLD);
		display.setGravity(Gravity.CENTER_VERTICAL | Gravity.END);
		display.setSingleLine(true);
		display.setPadding(dp(12), dp(8), dp(12), dp(8));
		root.addView(display, new LinearLayout.LayoutParams(-1, 0, 1.2f));

		String[][] keys = {
			{"7", "8", "9", "÷"},
			{"4", "5", "6", "×"},
			{"1", "2", "3", "−"},
			{"C", "0", ".", "+"},
			{"±", "⌫", "="}
		};
		for (String[] rowKeys : keys) {
			LinearLayout row = new LinearLayout(this);
			row.setOrientation(LinearLayout.HORIZONTAL);
			for (String key : rowKeys) {
				Button button = new Button(this);
				button.setText(key);
				button.setTextSize(22);
				button.setOnClickListener(v -> onKey(key));
				LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(0, -1, 1f);
				params.setMargins(dp(3), dp(3), dp(3), dp(3));
				row.addView(button, params);
			}
			LinearLayout.LayoutParams rowParams = new LinearLayout.LayoutParams(-1, 0, 1f);
			root.addView(row, rowParams);
		}
		return root;
	}

	private void onKey(String key) {
		if (key.length() == 1 && key.charAt(0) >= '0' && key.charAt(0) <= '9') {
			if (startNewNumber || display.getText().toString().equals("0")) {
				display.setText(key);
			} else {
				display.append(key);
			}
			startNewNumber = false;
			return;
		}

		switch (key) {
			case ".":
				if (startNewNumber) {
					display.setText("0.");
					startNewNumber = false;
				} else if (!display.getText().toString().contains(".")) {
					display.append(".");
				}
				break;
			case "C":
				display.setText("0");
				storedValue = 0;
				pendingOperation = null;
				startNewNumber = true;
				break;
			case "⌫":
				if (!startNewNumber) {
					String current = display.getText().toString();
					display.setText(current.length() <= 1 || (current.length() == 2 && current.startsWith("-"))
							? "0" : current.substring(0, current.length() - 1));
				}
				break;
			case "±":
				double current = currentValue();
				display.setText(format(-current));
				startNewNumber = false;
				break;
			case "+":
			case "−":
			case "×":
			case "÷":
				chooseOperation(key);
				break;
			case "=":
				calculate();
				break;
			default:
				break;
		}
	}

	private void chooseOperation(String operation) {
		double current = currentValue();
		if (pendingOperation != null && !startNewNumber) {
			if (!applyOperation(current)) return;
			current = storedValue;
			display.setText(format(current));
		}
		storedValue = current;
		pendingOperation = operation;
		startNewNumber = true;
	}

	private void calculate() {
		if (pendingOperation == null) return;
		double second = currentValue();
		if (!applyOperation(second)) return;
		display.setText(format(storedValue));
		pendingOperation = null;
		startNewNumber = true;
	}

	private boolean applyOperation(double second) {
		switch (pendingOperation) {
			case "+": storedValue += second; break;
			case "−": storedValue -= second; break;
			case "×": storedValue *= second; break;
			case "÷":
				if (second == 0) {
					Toast.makeText(this, "Nie można dzielić przez zero.", Toast.LENGTH_SHORT).show();
					return false;
				}
				storedValue /= second;
				break;
			default: return false;
		}
		if (Double.isInfinite(storedValue) || Double.isNaN(storedValue)) {
			Toast.makeText(this, "Wynik jest poza zakresem.", Toast.LENGTH_SHORT).show();
			storedValue = 0;
			display.setText("0");
			pendingOperation = null;
			startNewNumber = true;
			return false;
		}
		return true;
	}

	private double currentValue() {
		try {
			return Double.parseDouble(display.getText().toString());
		} catch (NumberFormatException exception) {
			return 0;
		}
	}

	private String format(double value) {
		DecimalFormatSymbols symbols = DecimalFormatSymbols.getInstance(Locale.US);
		return new DecimalFormat("0.##########", symbols).format(value);
	}

	private int dp(int value) {
		return Math.round(value * getResources().getDisplayMetrics().density);
	}
}
