// Josh's Chess Trainer on iPhone: the grandmaster's voice with Apple's speech synthesiser.
// Same C functions as the WebGL plugin, so Speech.cs uses one code path for both.
#import <AVFoundation/AVFoundation.h>

@interface KfSpeaker : NSObject <AVSpeechSynthesizerDelegate>
@property (nonatomic, strong) AVSpeechSynthesizer *synth;
@property (nonatomic) int state;   // 0 waiting, 1 speaking, 2 finished
@property (nonatomic) int heard;
@property (nonatomic) double startedAt;
@property (nonatomic) double queuedAt;
@property (nonatomic, strong) AVSpeechUtterance *current;   // only this line may change the state
@end

@implementation KfSpeaker
- (instancetype)init {
  if ((self = [super init])) { _synth = [AVSpeechSynthesizer new]; _synth.delegate = self; _state = 2; }
  return self;
}
// stopSpeakingAtBoundary: is asynchronous, so a cancelled earlier line can report in after the next one was queued:
// callbacks for any utterance other than the current one are ignored.
- (void)speechSynthesizer:(AVSpeechSynthesizer *)s didStartSpeechUtterance:(AVSpeechUtterance *)u {
  if (u != self.current) return;
  self.state = 1; self.heard = 1; self.startedAt = CACurrentMediaTime();
}
- (void)speechSynthesizer:(AVSpeechSynthesizer *)s didFinishSpeechUtterance:(AVSpeechUtterance *)u { if (u == self.current) self.state = 2; }
- (void)speechSynthesizer:(AVSpeechSynthesizer *)s didCancelSpeechUtterance:(AVSpeechUtterance *)u { if (u == self.current) self.state = 2; }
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
    KfSpeaker *k = Speaker();
    NSString *s = text ? [NSString stringWithUTF8String:text] : nil;
    if (s.length == 0) { k.current = nil; k.state = 2; return 0; }   // nothing we can say: never leave Unity waiting
    // Ambient on purpose: the ring/silent switch mutes Master Aldric just like the game's music.
    [[AVAudioSession sharedInstance] setCategory:AVAudioSessionCategoryAmbient error:nil];
    [k.synth stopSpeakingAtBoundary:AVSpeechBoundaryImmediate];
    AVSpeechUtterance *u = [AVSpeechUtterance speechUtteranceWithString:s];
    u.voice = BestVoice();
    u.rate = AVSpeechUtteranceDefaultSpeechRate * 0.92f;
    u.pitchMultiplier = 0.85f;
    u.volume = volume;
    k.current = u; k.state = 0; k.heard = 0; k.queuedAt = CACurrentMediaTime();
    [k.synth speakUtterance:u];
    return 1;
  }
  int WebSpeechState() {
    KfSpeaker *k = Speaker();
    // speakUtterance: has no error result: if the line hasn't started after 4 s and nothing is speaking, treat it
    // as failed (no voice installed, audio session refused) so Speech.cs falls back to subtitles instead of waiting 30 s
    if (k.state == 0 && CACurrentMediaTime() - k.queuedAt > 4.0 && !k.synth.speaking) { k.current = nil; k.state = 2; }
    return k.state;
  }
  float WebSpeechLevel() {
    KfSpeaker *k = Speaker();
    if (k.state != 1) return 0;
    double t = CACurrentMediaTime() - k.startedAt;
    return (float)(0.35 + 0.3 * fabs(sin(t * 9.0)) + 0.15 * fabs(sin(t * 23.0)));  // a talking-mouth wobble
  }
  int WebSpeechHeard() { return Speaker().heard; }
  void WebSpeechStop() { KfSpeaker *k = Speaker(); k.current = nil; [k.synth stopSpeakingAtBoundary:AVSpeechBoundaryImmediate]; k.state = 2; }
}
