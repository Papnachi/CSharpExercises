package pl.papnachi.csharpexercises.quiz;

import android.app.Activity;
import android.os.Bundle;
import android.view.Gravity;
import android.view.View;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.TextView;

public final class MainActivity extends Activity {
	private static final Question[] QUESTIONS = {
		new Question("Ile wynosi 7 × 8?", new String[]{"54", "56", "64", "48"}, 1),
		new Question("Która planeta jest najbliżej Słońca?", new String[]{"Wenus", "Mars", "Merkury", "Ziemia"}, 2),
		new Question("Ile boków ma sześciokąt?", new String[]{"5", "6", "7", "8"}, 1),
		new Question("Jaki jest wynik 15 + 27?", new String[]{"32", "40", "42", "52"}, 2),
		new Question("Który ocean jest największy?", new String[]{"Atlantycki", "Indyjski", "Arktyczny", "Spokojny"}, 3)
	};

	private TextView progress;
	private TextView questionText;
	private RadioGroup answers;
	private Button nextButton;
	private int questionIndex;
	private int score;
	private boolean finished;

	@Override
	protected void onCreate(Bundle state) {
		super.onCreate(state);
		getWindow().setStatusBarColor(0xFF6A1B9A);
		getWindow().setNavigationBarColor(0xFF6A1B9A);
		setContentView(createLayout());
		showQuestion();
	}

	private View createLayout() {
		LinearLayout root = new LinearLayout(this);
		root.setOrientation(LinearLayout.VERTICAL);
		root.setPadding(dp(20), dp(20), dp(20), dp(20));
		root.setFitsSystemWindows(true);

		progress = new TextView(this);
		progress.setTextSize(17);
		root.addView(progress, new LinearLayout.LayoutParams(-1, dp(44)));

		questionText = new TextView(this);
		questionText.setTextSize(22);
		questionText.setGravity(Gravity.CENTER_VERTICAL);
		root.addView(questionText, new LinearLayout.LayoutParams(-1, dp(100)));

		answers = new RadioGroup(this);
		answers.setOrientation(RadioGroup.VERTICAL);
		root.addView(answers, new LinearLayout.LayoutParams(-1, 0, 1f));

		nextButton = new Button(this);
		nextButton.setText("Dalej");
		nextButton.setOnClickListener(v -> next());
		root.addView(nextButton, new LinearLayout.LayoutParams(-1, dp(56)));
		return root;
	}

	private void showQuestion() {
		Question question = QUESTIONS[questionIndex];
		progress.setText("Pytanie " + (questionIndex + 1) + " z " + QUESTIONS.length + "   •   Punkty: " + score);
		questionText.setText(question.text);
		answers.removeAllViews();
		for (String option : question.options) {
			RadioButton radio = new RadioButton(this);
			radio.setText(option);
			radio.setTextSize(18);
			radio.setId(View.generateViewId());
			answers.addView(radio, new RadioGroup.LayoutParams(-1, dp(52)));
		}
		nextButton.setText(questionIndex == QUESTIONS.length - 1 ? "Zakończ quiz" : "Dalej");
	}

	private void next() {
		if (finished) {
			questionIndex = 0;
			score = 0;
			finished = false;
			showQuestion();
			return;
		}
		int selectedId = answers.getCheckedRadioButtonId();
		if (selectedId == -1) {
			questionText.setError("Zaznacz odpowiedź, aby kontynuować.");
			return;
		}
		questionText.setError(null);
		int selectedIndex = answers.indexOfChild(findViewById(selectedId));
		if (selectedIndex == QUESTIONS[questionIndex].correctIndex) score++;

		questionIndex++;
		if (questionIndex < QUESTIONS.length) {
			showQuestion();
			return;
		}

		finished = true;
		int percentage = score * 100 / QUESTIONS.length;
		progress.setText("Quiz zakończony");
		questionText.setText("Wynik: " + score + " / " + QUESTIONS.length + " (" + percentage + "%)");
		answers.removeAllViews();
		nextButton.setText("Zagraj ponownie");
	}

	private int dp(int value) {
		return Math.round(value * getResources().getDisplayMetrics().density);
	}

	private static final class Question {
		final String text;
		final String[] options;
		final int correctIndex;

		Question(String text, String[] options, int correctIndex) {
			this.text = text;
			this.options = options;
			this.correctIndex = correctIndex;
		}
	}
}
