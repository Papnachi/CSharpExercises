package pl.papnachi.csharpexercises.shoppinglist;

import android.app.Activity;
import android.os.Bundle;
import android.graphics.Paint;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.TextView;
import android.widget.Toast;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;
import java.util.ArrayList;

public final class MainActivity extends Activity {
	private static final String PREFERENCES = "lista_zakupow";
	private static final String ITEMS_KEY = "pozycje";
	private final ArrayList<ShoppingItem> items = new ArrayList<>();
	private ShoppingAdapter adapter;
	private EditText input;

	@Override
	protected void onCreate(Bundle state) {
		super.onCreate(state);
		getWindow().setStatusBarColor(0xFF2E7D32);
		getWindow().setNavigationBarColor(0xFF2E7D32);
		loadItems();
		setContentView(createLayout());
	}

	private View createLayout() {
		LinearLayout root = new LinearLayout(this);
		root.setOrientation(LinearLayout.VERTICAL);
		root.setPadding(dp(12), dp(12), dp(12), dp(12));
		root.setFitsSystemWindows(true);

		TextView heading = new TextView(this);
		heading.setText("Lista zakupów / zadań");
		heading.setTextSize(22);
		heading.setPadding(0, 0, 0, dp(10));
		root.addView(heading);

		LinearLayout addRow = new LinearLayout(this);
		addRow.setGravity(Gravity.CENTER_VERTICAL);
		input = new EditText(this);
		input.setSingleLine(true);
		input.setHint("Dodaj pozycję");
		addRow.addView(input, new LinearLayout.LayoutParams(0, dp(52), 1f));
		Button add = new Button(this);
		add.setText("Dodaj");
		add.setOnClickListener(v -> addItem());
		addRow.addView(add);
		root.addView(addRow);

		FrameLayout listContainer = new FrameLayout(this);
		ListView list = new ListView(this);
		TextView empty = new TextView(this);
		empty.setText("Lista jest pusta. Dodaj pierwszą pozycję.");
		empty.setTextSize(16);
		empty.setGravity(Gravity.CENTER);
		listContainer.addView(list, new FrameLayout.LayoutParams(-1, -1));
		listContainer.addView(empty, new FrameLayout.LayoutParams(-1, -1));
		root.addView(listContainer, new LinearLayout.LayoutParams(-1, 0, 1f));
		list.setEmptyView(empty);
		adapter = new ShoppingAdapter();
		list.setAdapter(adapter);
		return root;
	}

	private void addItem() {
		String text = input.getText().toString().trim();
		if (text.isEmpty()) {
			input.setError("Wpisz nazwę pozycji");
			return;
		}
		items.add(new ShoppingItem(text, false));
		input.setText("");
		input.setError(null);
		saveItems();
		adapter.notifyDataSetChanged();
	}

	private void loadItems() {
		String saved = getSharedPreferences(PREFERENCES, MODE_PRIVATE).getString(ITEMS_KEY, null);
		if (saved == null) return;
		try {
			JSONArray array = new JSONArray(saved);
			for (int i = 0; i < array.length(); i++) {
				JSONObject object = array.getJSONObject(i);
				items.add(new ShoppingItem(object.getString("text"), object.getBoolean("done")));
			}
		} catch (JSONException exception) {
			Toast.makeText(this, "Nie udało się odczytać zapisanej listy.", Toast.LENGTH_LONG).show();
		}
	}

	private void saveItems() {
		JSONArray array = new JSONArray();
		try {
			for (ShoppingItem item : items) {
				JSONObject object = new JSONObject();
				object.put("text", item.text);
				object.put("done", item.done);
				array.put(object);
			}
		} catch (JSONException exception) {
			Toast.makeText(this, "Nie udało się zapisać listy.", Toast.LENGTH_LONG).show();
			return;
		}
		getSharedPreferences(PREFERENCES, MODE_PRIVATE).edit().putString(ITEMS_KEY, array.toString()).apply();
	}

	private final class ShoppingAdapter extends ArrayAdapter<ShoppingItem> {
		ShoppingAdapter() {
			super(MainActivity.this, android.R.layout.simple_list_item_1, items);
		}

		@Override
		public View getView(int position, View convertView, ViewGroup parent) {
			ShoppingItem item = getItem(position);
			if (item == null) return new View(MainActivity.this);

			LinearLayout row = new LinearLayout(MainActivity.this);
			row.setGravity(Gravity.CENTER_VERTICAL);
			row.setPadding(dp(4), dp(2), dp(4), dp(2));
			CheckBox checkBox = new CheckBox(MainActivity.this);
			checkBox.setText(item.text);
			checkBox.setTextSize(16);
			checkBox.setChecked(item.done);
			checkBox.setPaintFlags(item.done
					? checkBox.getPaintFlags() | Paint.STRIKE_THRU_TEXT_FLAG
					: checkBox.getPaintFlags() & ~Paint.STRIKE_THRU_TEXT_FLAG);
			checkBox.setOnCheckedChangeListener((button, checked) -> {
				item.done = checked;
				button.setPaintFlags(checked
						? button.getPaintFlags() | Paint.STRIKE_THRU_TEXT_FLAG
						: button.getPaintFlags() & ~Paint.STRIKE_THRU_TEXT_FLAG);
				saveItems();
			});
			row.addView(checkBox, new LinearLayout.LayoutParams(0, dp(52), 1f));

			Button remove = new Button(MainActivity.this);
			remove.setText("Usuń");
			remove.setOnClickListener(v -> {
				items.remove(item);
				saveItems();
				notifyDataSetChanged();
			});
			row.addView(remove);
			return row;
		}
	}

	private static final class ShoppingItem {
		final String text;
		boolean done;

		ShoppingItem(String text, boolean done) {
			this.text = text;
			this.done = done;
		}
	}

	private int dp(int value) {
		return Math.round(value * getResources().getDisplayMetrics().density);
	}
}
