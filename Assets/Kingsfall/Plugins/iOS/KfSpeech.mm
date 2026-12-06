// Josh's Chess Trainer on iPhone: the grandmaster's voice with Apple's speech synthesiser.
// Same C functions as the WebGL plugin, so Speech.cs uses one code path for both.
#import <AVFoundation/AVFoundation.h>

@interface KfSpeaker : NSObject <AVSpeechSynthesizerDelegate>
@property (nonatomic, strong) AVSpeechSynthesizer *synth;
@property (nonatomic) int state;   // 0 waiting, 1 speaking, 2 finished
@property (nonatomic) int heard;
@property (nonatomic) double startedAt;
@end

@implementation KfSpeaker
- (instancetype)init {
  if ((self = [super init])) { _synth = [AVSpeechSynthesizer new]; _synth.delegate = self; _state = 2; }
  return self;
}
- (void)speechSynthesizer:(AVSpeechSynthesizer *)s didStartSpeechUtterance:(AVSpeechUtterance *)u { self.state = 1; self.heard = 1; self.startedAt = CACurrentMediaTime(); }
- (void)speechSynthesizer:(AVSpeechSynthesizer *)s didFinishSpeechUtterance:(AVSpeechUtterance *)u { self.state = 2; }
- (void)speechSynthesizer:(AVSpeechSynthesizer *)s didCancelSpeechUtterance:(AVSpeechUtterance *)u { self.state = 2; }
@end

static KfSpeaker *speaker;
static KfSpeaker *Speaker() { if (!speaker) speaker = [KfSpeaker new]; return speaker; }

static AVSpeechSynthesisVoice *BestVoice() {
  // a deep British male voice suits Master Aldric; fall back to any en-GB voice
  AVSpeechSynthesisVoice *best = nil;
  for (AVSpeechSynthesisVoice *v in [AVSpeechSynthesisVoice speechVoices]) {
    if (![v.language isEqualToString:@"en-GB"]) continue;
    if (v.gender == AVSpeechSynthesisVoiceGenderMale && (!best || v.quality > best.quality || best.gender != AVSpeechSynthesisVoiceGenderMale)) best = v;
    else if (!best) best = v;
  }
  return best ?: [AVSpeechSynthesisVoice voiceWithLanguage:@"en-GB"];
}

extern "C" {
  int WebSpeechAvailable() { return 1; }
  void WebSpeechPrepare(const char *text) {}
  int WebSpeak(const char *text, float volume) {
    if (!text) return 0;
    [[AVAudioSession sharedInstance] setCategory:AVAudioSessionCategoryAmbient error:nil];
    KfSpeaker *k = Speaker();
    [k.synth stopSpeakingAtBoundary:AVSpeechBoundaryImmediate];
    AVSpeechUtterance *u = [AVSpeechUtterance speechUtteranceWithString:[NSString stringWithUTF8String:text]];
    u.voice = BestVoice();
    u.rate = AVSpeechUtteranceDefaultSpeechRate * 0.92f;
    u.pitchMultiplier = 0.85f;
    u.volume = volume;
    k.state = 0; k.heard = 0;
    [k.synth speakUtterance:u];
    return 1;
  }
  int WebSpeechState() { return Speaker().state; }
  float WebSpeechLevel() {
    KfSpeaker *k = Speaker();
    if (k.state != 1) return 0;
    double t = CACurrentMediaTime() - k.startedAt;
    return (float)(0.35 + 0.3 * fabs(sin(t * 9.0)) + 0.15 * fabs(sin(t * 23.0)));  // a talking-mouth wobble
  }
  int WebSpeechHeard() { return Speaker().heard; }
  void WebSpeechStop() { [Speaker().synth stopSpeakingAtBoundary:AVSpeechBoundaryImmediate]; Speaker().state = 2; }
}
